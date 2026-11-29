using System.ComponentModel.DataAnnotations;

namespace ContactListBackend.Dtos
{
    // Wspólne pola i walidacja dla tworzenia i edycji; abstrakcyjna, bo sama nie jest żądaniem.
    // init pozwala ustawić wartość tylko przy tworzeniu obiektu (odczyt JSON).
    public abstract class ContactWriteDto
    {
        // Hasło: 8-128 znaków, mała i wielka litera, cyfra oraz znak specjalny.
        protected const string PasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,128}$";
        protected const string PasswordMessage =
            "Hasło musi mieć 8-128 znaków, małą i wielką literę, cyfrę oraz znak specjalny.";

        [Required]
        [MaxLength(20)]
        public string Name { get; init; } = string.Empty;

        [Required]
        [MaxLength(25)]
        public string LastName { get; init; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(254)]
        public string Email { get; init; } = string.Empty;

        // [Phone] sprawdza tylko, czy tekst wygląda jak numer (cyfry, spacje, +, -, nawiasy).
        [Required]
        [Phone]
        [MaxLength(20)]
        public string PhoneNumber { get; init; } = string.Empty;

        // Typ nullowalny, żeby [Required] wyłapał brak daty w JSON zamiast przyjąć domyślne 0001-01-01.
        [Required]
        public DateOnly? DateOfBirth { get; init; }

        // Brak kategorii w JSON daje 0, a [Required] nie odrzuca zera przy int - dlatego [Range] od 1.
        // To, czy kategoria istnieje w bazie, sprawdza serwis.
        [Range(1, int.MaxValue, ErrorMessage = "Wybierz kategorię.")]
        public int CategoryId { get; init; }

        // Podkategoria jest opcjonalna - [Range] pomija null, odrzuca tylko 0 i liczby ujemne.
        [Range(1, int.MaxValue, ErrorMessage = "Wybierz poprawną podkategorię.")]
        public int? BusinessSubCategoryId { get; init; }

        [MaxLength(20)]
        public string? OtherCategory { get; init; }
    }
}
