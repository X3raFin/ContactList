# ContactList

Aplikacja webowa do zarządzania listą kontaktów. Składa się z backendu (REST API w ASP.NET Core, C#),
bazy danych PostgreSQL i frontendu w React (aplikacja jednostronicowa, SPA).
Lista i szczegóły kontaktów są dostępne bez logowania, a dodawanie, edycja i usuwanie wymagają zalogowania.

## 1. Uruchomienie

Do uruchomienia potrzebny jest tylko **Docker Desktop**, który musi być włączony przed wykonaniem poniższych komend.
Backend i frontend są kompilowane wewnątrz kontenerów Dockera, więc nie trzeba instalować .NET SDK ani Node.js.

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

Przy uruchomieniu backend sam tworzy w bazie danych wszystkie tabele (wykonuje migracje Entity Framework Core)
i wypełnia je danymi startowymi. Baza danych przechowuje dane wyłącznie w pamięci RAM, a nie na dysku.
Po zatrzymaniu aplikacji (na przykład klawiszami Ctrl+C albo komendą `docker compose down`) wszystkie zmiany w danych
zostają utracone, a przy kolejnym uruchomieniu baza jest tworzona od nowa z danymi startowymi.

> [!IMPORTANT]
> **KONTA TESTOWE**
>
> **Każdy z 23 kontaktów startowych jest jednocześnie kontem użytkownika.**
>
> - **Hasło do każdego konta: `Test123!Haslo`**
> - **Przykładowe loginy: `anna.kowalska@example.com`, `piotr.nowak@example.com`**

| Część aplikacji | Adres |
| --- | --- |
| Aplikacja w przeglądarce (frontend) | http://localhost:5173 |
| REST API (backend) | http://localhost:8080/api |
| Dokumentacja OpenAPI | http://localhost:8080/openapi/v1.json |
| Baza danych PostgreSQL | localhost:5432 |

Kompilacja bez Dockera (wymaga zainstalowanego .NET SDK 10 i Node.js 22):

```powershell
dotnet build ContactListBackend/ContactListBackend.slnx
```

```powershell
cd ContactListFrontend; npm install; npm run build
```

## 2. Specyfikacja techniczna

### Architektura

Backend ma układ warstwowy. Żądanie HTTP trafia do kontrolera, kontroler wywołuje serwis, a serwis odczytuje
i zapisuje dane w bazie PostgreSQL przez `AppDbContext` (Entity Framework Core).
Kontrolery tylko przyjmują żądania i zwracają odpowiedzi, a cała logika biznesowa znajduje się w serwisach.
Serwisy zgłaszają błędy wyjątkami, które `GlobalExceptionHandler` zamienia na odpowiedzi HTTP w formacie ProblemDetails.
Każdy serwis ma interfejs z tymi samymi metodami publicznymi (`IContactService`, `IAuthService`, `ITokenService`,
`IAuthCookieService`, `ICategoryService`, `IBusinessSubCategoryService`) i jest przekazywany do kontrolerów
przez wbudowany w ASP.NET Core mechanizm wstrzykiwania zależności (DI).

Logowanie: po poprawnym zalogowaniu backend tworzy token JWT i zapisuje go w ciasteczku `HttpOnly`,
do którego JavaScript w przeglądarce nie ma dostępu. Przeglądarka dołącza to ciasteczko do każdego kolejnego żądania.
Backend przy każdym żądaniu odczytuje token z ciasteczka i sprawdza jego podpis oraz datę ważności,
a atrybut `[Authorize]` na metodzie kontrolera przepuszcza tylko zalogowanych użytkowników.
Kontakt jest jednocześnie kontem użytkownika: logowanie odbywa się emailem i hasłem kontaktu.

### Bezpieczeństwo

- hasła są przechowywane wyłącznie jako hash PBKDF2 z solą (`PasswordHasher`), a backend nigdy nie zwraca hasła ani jego hashu,
- token JWT jest zapisany w ciasteczku z flagami `HttpOnly`, `Secure` i `SameSite=Strict`, więc skrypt wstrzyknięty na stronę (atak XSS) nie może go odczytać,
- logowanie jest ograniczone do 5 prób na minutę z jednego adresu IP, a po przekroczeniu limitu backend zwraca kod 429,
- przy błędnym emailu i przy błędnym haśle backend zwraca ten sam komunikat, więc nie da się sprawdzić, czy dany email istnieje,
- dane wejściowe są walidowane w klasach DTO oraz w regułach biznesowych serwisu,
- przy nieoczekiwanym błędzie (kod 500) klient dostaje ogólny komunikat, a szczegóły techniczne trafiają tylko do logów,
- CORS dopuszcza żądania tylko z adresu frontendu,
- sekrety (hasło do bazy danych i klucz JWT) są w pliku `.env`, który nie trafia do repozytorium.

**Znane ograniczenie:** token JWT jest bezstanowy, więc po usunięciu konta pozostaje ważny aż do wygaśnięcia,
czyli maksymalnie przez 60 minut. Rozwiązaniem byłoby sprawdzanie w zdarzeniu `OnTokenValidated`,
czy użytkownik nadal istnieje w bazie danych.

### Backend – `ContactListBackend/ContactListBackend`

#### `Program.cs`

Punkt startowy backendu. Rejestruje w mechanizmie wstrzykiwania zależności serwisy, `AppDbContext`,
uwierzytelnianie JWT (token odczytywany z ciasteczka), obsługę wyjątków, CORS dla adresu frontendu i limit prób logowania.
Przy starcie wykonuje migracje bazy danych, a potem ustawia kolejność kroków (middleware), przez które przechodzi
każde żądanie: obsługa błędów, CORS, limit żądań, uwierzytelnianie, autoryzacja i na końcu kontrolery.

#### Kontrolery (`Controllers/`)

| Klasa | Metoda | Endpoint | Opis |
| --- | --- | --- | --- |
| `AuthController` | `Login` | `POST /api/auth/login` | Sprawdza email i hasło, ustawia ciasteczko z tokenem i zwraca dane użytkownika. Maksymalnie 5 prób na minutę z jednego adresu IP. |
| | `Logout` | `POST /api/auth/logout` | Usuwa ciasteczko z tokenem i zwraca kod 204 No Content. |
| | `Me` | `GET /api/auth/me` | Zwraca dane zalogowanego użytkownika odczytane z tokenu. Wymaga zalogowania. |
| `ContactsController` | `GetAll` | `GET /api/contacts?page=1&pageSize=20` | Zwraca jedną stronę listy kontaktów. |
| | `GetById` | `GET /api/contacts/{id}` | Zwraca szczegóły kontaktu. |
| | `Create` | `POST /api/contacts` | Dodaje kontakt i zwraca kod 201 Created. Wymaga zalogowania. |
| | `Update` | `PUT /api/contacts/{id}` | Zapisuje zmiany kontaktu i zwraca kod 204 No Content. Wymaga zalogowania. |
| | `Delete` | `DELETE /api/contacts/{id}` | Usuwa kontakt i zwraca kod 204 No Content. Wymaga zalogowania. |
| `CategoriesController` | `GetAll` | `GET /api/categories` | Zwraca słownik kategorii. |
| `BusinessSubCategoriesController` | `GetAll` | `GET /api/business-subcategories` | Zwraca słownik podkategorii służbowych. |

#### Serwisy (`Services/`)

| Klasa | Metoda | Opis |
| --- | --- | --- |
| `ContactService` | `GetPageAsync` | Pobiera stronę kontaktów posortowanych po nazwisku i imieniu oraz liczbę wszystkich kontaktów i stron. |
| | `GetByIdAsync` | Pobiera szczegóły kontaktu razem z nazwami kategorii i podkategorii. Gdy kontakt nie istnieje, rzuca `NotFoundException`. |
| | `CreateAsync` | Waliduje dane, hashuje hasło, zapisuje kontakt i zwraca jego szczegóły. |
| | `UpdateAsync` | Waliduje i zapisuje zmiany; hasło zmienia tylko wtedy, gdy podano nowe. |
| | `DeleteAsync` | Usuwa kontakt jednym zapytaniem `DELETE`. Gdy kontakt nie istnieje, rzuca `NotFoundException`. |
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
| `Category` | Słownik kategorii: `Business`, `Personal`, `Other` (w interfejsie wyświetlane jako służbowy, prywatny, inny). |
| `BusinessSubCategory` | Słownik podkategorii służbowych: `Boss`, `Client`, `Employee` (w interfejsie wyświetlane jako szef, klient, pracownik). |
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
| `GlobalExceptionHandler` | `TryHandleAsync` zamienia wyjątek na odpowiedź w formacie ProblemDetails z kodem: 401 dla `UnauthorizedException`, 404 dla `NotFoundException`, 409 dla `ConflictException` i 400 dla `BusinessRuleException`. Pozostałe wyjątki dają kod 500 z ogólnym komunikatem, a szczegóły trafiają tylko do logów. |
| `UnauthorizedException`, `NotFoundException`, `ConflictException`, `BusinessRuleException` | Wyjątki aplikacji rzucane przez serwisy. |
| `JwtOptions` | Ustawienia JWT z sekcji `Jwt`: klucz o długości co najmniej 32 znaków, wystawca, odbiorca i czas ważności tokenu. Poprawność ustawień jest sprawdzana przy starcie aplikacji. |

### Frontend – `ContactListFrontend/src`

Aplikacja jednostronicowa bez routera: jedna strona z listą kontaktów, a szczegóły, formularze i potwierdzenie usunięcia
otwierają się w oknach modalnych.

| Moduł | Opis |
| --- | --- |
| `main.tsx` | Start aplikacji: montuje `App` w `AuthProvider` i kontener powiadomień (toastów). |
| `App.tsx` | Główny komponent strony: nagłówek, lista kontaktów i obsługa okien modalnych. |
| `api/client.ts` | Instancja axios z adresem backendu, wysyłająca ciasteczka przy każdym żądaniu. Gdy backend zwróci kod 401, wylogowuje użytkownika. |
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
| `types/` | Typy TypeScript odpowiadające klasom DTO z backendu. |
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
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.15 | Tworzenie migracji, używane tylko podczas pisania aplikacji. |

### Frontend

| Biblioteka | Wersja | Zastosowanie |
| --- | --- | --- |
| React, React DOM | 19.3 | Interfejs użytkownika. |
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
| Docker, Docker Compose | Uruchomienie bazy danych, backendu i frontendu jedną komendą. |
| nginx 1.29 | Serwowanie zbudowanego frontendu w kontenerze. |
