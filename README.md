# ContactList

Aplikacja webowa do zarządzania listą kontaktów: REST API w ASP.NET Core (C#), baza PostgreSQL i SPA w React.
Lista i szczegóły kontaktów są publiczne, a dodawanie, edycja i usuwanie wymagają zalogowania.

## 1. Uruchomienie

Wymagany jest tylko **Docker Desktop** (uruchomiony przed wykonaniem komend) – kompilacja backendu i frontendu
odbywa się w kontenerach.

1. Sklonuj repozytorium i przejdź do jego folderu.
2. W głównym folderze repozytorium utwórz plik `.env` o zawartości:

   ```env
   POSTGRES_USER=postgres
   POSTGRES_PASSWORD=LocalPassword123
   POSTGRES_DB=ContactListDb
   JWT_KEY=ulowkvmcBwPc7qNQojUIjWTBXPp+GmmtTUEQWloCEX2FaBqzBmOILL3hkm5+bCCFtrhrKZaNAj8PzwGL0+sibg==
   ```

3. Zbuduj i uruchom aplikację:

   ```powershell
   docker compose up --build
   ```

4. Otwórz **http://localhost:5173**.

Przy pierwszym starcie API samo tworzy tabele (migracje) i wypełnia je danymi startowymi. Baza działa w pamięci kontenera,
więc po jego zatrzymaniu dane wracają do stanu początkowego.

**Konta testowe:** każdy z 23 kontaktów startowych jest kontem z hasłem `Test123!Haslo`,
np. `anna.kowalska@example.com` lub `piotr.nowak@example.com`.

| Usługa | Adres |
| --- | --- |
| Aplikacja (SPA) | http://localhost:5173 |
| REST API | http://localhost:8080/api |
| Dokumentacja OpenAPI | http://localhost:8080/openapi/v1.json |
| PostgreSQL | localhost:5432 |

Kompilacja bez Dockera (wymaga .NET SDK 10 i Node.js 22):

```powershell
dotnet build ContactListBackend/ContactListBackend.slnx
```

```powershell
cd ContactListFrontend; npm install; npm run build
```

## 2. Specyfikacja techniczna

### Architektura

Backend ma układ warstwowy: **kontroler → serwis → AppDbContext (EF Core) → PostgreSQL**.
Kontrolery tylko przyjmują żądania i zwracają odpowiedzi, logika biznesowa jest w serwisach.
Serwisy zgłaszają błędy wyjątkami, które `GlobalExceptionHandler` zamienia na odpowiedzi HTTP w formacie ProblemDetails.
Każdy serwis ma interfejs z tymi samymi metodami publicznymi (`IContactService`, `IAuthService`, `ITokenService`,
`IAuthCookieService`, `ICategoryService`, `IBusinessSubCategoryService`) i jest wstrzykiwany przez kontener DI.

Logowanie: API wydaje token JWT i zapisuje go w ciasteczku `HttpOnly`, niedostępnym dla JavaScriptu.
Przy każdym żądaniu middleware JwtBearer odczytuje token z ciasteczka i go weryfikuje, a `[Authorize]` przepuszcza
tylko zalogowanych użytkowników. Kontakt jest jednocześnie kontem użytkownika (logowanie emailem i hasłem kontaktu).

### Bezpieczeństwo

- hasła przechowywane wyłącznie jako hash PBKDF2 z solą (`PasswordHasher`); API nigdy nie zwraca hasła ani hashu,
- token JWT w ciasteczku `HttpOnly`, `Secure`, `SameSite=Strict` – JavaScript nie ma do niego dostępu (ochrona przed kradzieżą przez XSS),
- limit 5 prób logowania na minutę z jednego adresu IP (429),
- ten sam komunikat przy złym emailu i złym haśle,
- walidacja danych w DTO i regułach biznesowych serwisu,
- błędy 500 bez szczegółów technicznych dla klienta (szczegóły tylko w logach),
- CORS ograniczony do adresu frontendu, sekrety (hasło bazy, klucz JWT) w pliku `.env`, który nie trafia do repozytorium.

**Znane ograniczenie:** token JWT jest bezstanowy, więc po usunięciu konta pozostaje ważny do wygaśnięcia
(maks. 60 minut). Rozwiązaniem byłoby sprawdzanie w `OnTokenValidated`, czy użytkownik nadal istnieje w bazie.

### Backend – `ContactListBackend/ContactListBackend`

#### `Program.cs`

Punkt startowy aplikacji. Rejestruje w kontenerze DI serwisy, `AppDbContext`, uwierzytelnianie JWT (token z ciasteczka),
obsługę wyjątków, CORS dla adresu frontendu i limit prób logowania. Przy starcie wykonuje migracje bazy,
a potem konfiguruje potok middleware: obsługa błędów → CORS → limit żądań → uwierzytelnianie → autoryzacja → kontrolery.

#### Kontrolery (`Controllers/`)

| Klasa | Metoda | Endpoint | Opis |
| --- | --- | --- | --- |
| `AuthController` | `Login` | `POST /api/auth/login` | Sprawdza email i hasło, ustawia ciasteczko z tokenem, zwraca dane użytkownika. Maks. 5 prób na minutę z jednego IP. |
| | `Logout` | `POST /api/auth/logout` | Usuwa ciasteczko z tokenem (204). |
| | `Me` | `GET /api/auth/me` | Zwraca dane zalogowanego użytkownika z tokenu. Wymaga logowania. |
| `ContactsController` | `GetAll` | `GET /api/contacts?page=1&pageSize=20` | Zwraca stronę listy kontaktów. |
| | `GetById` | `GET /api/contacts/{id}` | Zwraca szczegóły kontaktu. |
| | `Create` | `POST /api/contacts` | Dodaje kontakt (201). Wymaga logowania. |
| | `Update` | `PUT /api/contacts/{id}` | Edytuje kontakt (204). Wymaga logowania. |
| | `Delete` | `DELETE /api/contacts/{id}` | Usuwa kontakt (204). Wymaga logowania. |
| `CategoriesController` | `GetAll` | `GET /api/categories` | Zwraca słownik kategorii. |
| `BusinessSubCategoriesController` | `GetAll` | `GET /api/business-subcategories` | Zwraca słownik podkategorii służbowych. |

#### Serwisy (`Services/`)

| Klasa | Metoda | Opis |
| --- | --- | --- |
| `ContactService` | `GetPageAsync` | Pobiera stronę kontaktów posortowanych po nazwisku i imieniu oraz liczbę wszystkich kontaktów i stron. |
| | `GetByIdAsync` | Pobiera szczegóły kontaktu razem z nazwami kategorii i podkategorii; brak kontaktu → `NotFoundException`. |
| | `CreateAsync` | Waliduje dane, hashuje hasło, zapisuje kontakt i zwraca jego szczegóły. |
| | `UpdateAsync` | Waliduje i zapisuje zmiany; hasło zmienia tylko wtedy, gdy podano nowe. |
| | `DeleteAsync` | Usuwa kontakt jednym zapytaniem `DELETE`; brak kontaktu → `NotFoundException`. |
| | `ValidateAsync` (prywatna) | Reguły biznesowe: unikalny email, istniejąca kategoria, podkategoria ze słownika tylko dla „służbowy”, własna podkategoria tylko dla „inny”, data urodzenia nie z przyszłości. |
| | `NormalizeEmail` (prywatna) | Usuwa spacje i zamienia email na małe litery. |
| `AuthService` | `LoginAsync` | Szuka kontaktu po emailu i weryfikuje hasło z hashem. Przy błędzie rzuca `UnauthorizedException` z tym samym komunikatem dla złego emaila i złego hasła. Zwraca token i dane użytkownika. |
| | `GetCurrentUser` | Odczytuje dane użytkownika z claimów tokenu (`sub`, `email`, `name`, `exp`). |
| `TokenService` | `CreateToken` | Tworzy token JWT podpisany HMAC-SHA256 z claimami użytkownika i czasem wygaśnięcia z konfiguracji. |
| `AuthCookieService` | `AppendAccessToken` | Dopisuje do odpowiedzi ciasteczko `access_token` (`HttpOnly`, `Secure`, `SameSite=Strict`, ścieżka `/api`). |
| | `DeleteAccessToken` | Usuwa ciasteczko z tokenem. |
| | `BaseOptions` (prywatna) | Wspólne ustawienia ciasteczka dla dodania i usunięcia. |
| `CategoryService` | `GetAllAsync` | Zwraca kategorie posortowane po nazwie. |
| `BusinessSubCategoryService` | `GetAllAsync` | Zwraca podkategorie służbowe posortowane po nazwie. |
| `AccessToken` (record) | – | Token i data jego wygaśnięcia (wynik `TokenService`). |
| `LoginResult` (record) | – | Token i dane użytkownika (wynik `AuthService.LoginAsync`). |

#### Dostęp do danych (`Data/`, `Entities/`, `Migrations/`)

| Klasa | Opis |
| --- | --- |
| `AppDbContext` | Kontekst EF Core z tabelami `Contacts`, `Categories`, `BusinessSubCategories`. `OnModelCreating` (Fluent API) ustawia unikalne indeksy (email kontaktu, nazwy słowników), relacje z blokadą usuwania używanych słowników oraz dane startowe: kategorie, podkategorie i 23 kontakty. |
| `Contact` | Kontakt: imię, nazwisko, email, hash hasła, kategoria, podkategoria służbowa lub własna, telefon, data urodzenia. |
| `Category` | Słownik kategorii: `Business`, `Personal`, `Other` (na froncie: służbowy, prywatny, inny). |
| `BusinessSubCategory` | Słownik podkategorii służbowych: `Boss`, `Client`, `Employee` (na froncie: szef, klient, pracownik). |
| `Migrations/` | Migracje EF Core tworzące schemat bazy i dane startowe. |

#### Obiekty żądań i odpowiedzi (`Dtos/`)

| Klasa | Opis |
| --- | --- |
| `ContactWriteDto` | Wspólne pola i walidacja dla dodawania i edycji kontaktu (wymagane pola, długości, format emaila i telefonu). |
| `CreateContactDto` | Dodawanie kontaktu, hasło wymagane: 8–128 znaków, mała i wielka litera, cyfra, znak specjalny. |
| `UpdateContactDto` | Edycja kontaktu, hasło opcjonalne – puste pole zostawia dotychczasowe. |
| `ContactListItemDto` | Kontakt na liście: id, imię, nazwisko, email, kategoria. |
| `ContactDetailsDto` | Szczegóły kontaktu bez hasła i jego hashu. |
| `PagedResultDto<T>` | Strona wyników: elementy, numer i rozmiar strony, liczba elementów i stron. |
| `PaginationQueryDto` | Parametry `page` i `pageSize` (1–100, domyślnie 20). |
| `LoginRequestDto` | Email i hasło do logowania. |
| `AuthUserDto` | Dane zalogowanego użytkownika i data wygaśnięcia sesji. |
| `CategoryDto`, `BusinessSubCategoryDto` | Pozycja słownika: id i nazwa. |

#### Wyjątki i konfiguracja (`Exceptions/`, `Configuration/`)

| Klasa | Opis |
| --- | --- |
| `GlobalExceptionHandler` | `TryHandleAsync` zamienia wyjątek na odpowiedź ProblemDetails: `UnauthorizedException` → 401, `NotFoundException` → 404, `ConflictException` → 409, `BusinessRuleException` → 400. Inne wyjątki → 500 z ogólnym komunikatem, szczegóły tylko w logach. |
| `UnauthorizedException`, `NotFoundException`, `ConflictException`, `BusinessRuleException` | Wyjątki aplikacji rzucane przez serwisy. |
| `JwtOptions` | Ustawienia JWT z sekcji `Jwt` (klucz min. 32 znaki, wystawca, odbiorca, czas ważności), walidowane przy starcie aplikacji. |

### Frontend – `ContactListFrontend/src`

SPA bez routera: jedna strona z listą kontaktów, a szczegóły, formularze i potwierdzenie usunięcia otwierają się w oknach modalnych.

| Moduł | Opis |
| --- | --- |
| `main.tsx` | Start aplikacji: montuje `App` w `AuthProvider` i kontener powiadomień (toastów). |
| `App.tsx` | Główny komponent strony: nagłówek, lista kontaktów i obsługa okien modalnych. |
| `api/client.ts` | Instancja axios z adresem API i wysyłaniem ciasteczek; przy 401 wywołuje wylogowanie. |
| `api/authApi.ts` | `login`, `logout`, `getCurrentUser`. |
| `api/contactsApi.ts` | `getContactsPage`, `getContact`, `createContact`, `updateContact`, `deleteContact`. |
| `api/dictionariesApi.ts` | `getCategories`, `getBusinessSubCategories`. |
| `api/errors.ts` | Odczyt błędów API (ProblemDetails) i komunikatów dla użytkownika. |
| `auth/AuthContext.ts`, `auth/AuthProvider.tsx`, `auth/useAuth.ts` | Stan logowania: sprawdza sesję przy starcie (`/api/auth/me`), loguje, wylogowuje i kończy sesję po wygaśnięciu tokenu. |
| `hooks/useContacts.ts` | Pobieranie stron listy kontaktów i stronicowanie. |
| `hooks/useDictionaries.ts` | Pobieranie kategorii i podkategorii do formularza. |
| `components/contacts/` | Tabela kontaktów, stronicowanie, okno szczegółów, formularz dodawania i edycji (`contactForm.ts` – walidacja po stronie klienta), potwierdzenie usunięcia. |
| `components/auth/` | Formularz logowania i menu zalogowanego użytkownika. |
| `components/layout/`, `components/ui/` | Nagłówek, tło i wspólne elementy interfejsu (przyciski, pola, okno modalne). |
| `types/` | Typy TypeScript odpowiadające DTO z API. |
| `constants/categories.ts` | Id kategorii „służbowy” i „inny” oraz polskie nazwy kategorii i podkategorii. |
| `utils/format.ts` | Formatowanie dat i inicjałów. |

## 3. Wykorzystane biblioteki

Wszystkie biblioteki są darmowe.

### Backend (.NET 10)

| Biblioteka | Wersja | Zastosowanie |
| --- | --- | --- |
| ASP.NET Core (`Microsoft.AspNetCore.App`) | 10.0 | Web API, kontrolery, DI, walidacja, CORS, rate limiting, ProblemDetails, `PasswordHasher` (hashowanie haseł PBKDF2). |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.15 | Uwierzytelnianie tokenem JWT, tworzenie tokenów (`JsonWebTokenHandler`). |
| `Microsoft.AspNetCore.OpenApi` | 10.0.15 | Dokument OpenAPI (`/openapi/v1.json`). |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | 10.0.4 | Entity Framework Core z dostawcą PostgreSQL. |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.15 | Tworzenie migracji (tylko w czasie developmentu). |

### Frontend

| Biblioteka | Wersja | Zastosowanie |
| --- | --- | --- |
| React, React DOM | 19.3 | Interfejs SPA. |
| axios | 1.21 | Zapytania HTTP do API. |
| sonner | 2.0 | Powiadomienia (toasty). |
| Vite, `@vitejs/plugin-react` | 8.4, 6.3 | Serwer deweloperski i budowanie aplikacji. |
| TypeScript | 7.0 | Typowanie kodu. |
| Tailwind CSS, `@tailwindcss/vite` | 4.3 | Style. |
| oxlint | 1.94 | Linter. |

### Infrastruktura

| Narzędzie | Zastosowanie |
| --- | --- |
| PostgreSQL 18 | Baza danych. |
| Docker, Docker Compose | Uruchomienie bazy, API i frontendu jedną komendą. |
| nginx 1.29 | Serwowanie zbudowanego frontendu w kontenerze. |
