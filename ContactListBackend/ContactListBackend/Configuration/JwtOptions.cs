using System.ComponentModel.DataAnnotations;

namespace ContactListBackend.Configuration
{
    public class JwtOptions
    {
        // Stałe przypisanie nazwy sekcji konfiguracji, by nie wprowadzać jej
        // ręcznie. Const w C# to odpowiednik static final, więc pole
        // przynależy do klasy, nie do tworzonych instancji.
        public const string SectionName = "Jwt";

        // Sekret do podpisywania i sprawdzania tokenów (z .env lub User Secrets, nigdy z repozytorium).
        // HMAC-SHA256 wymaga klucza co najmniej 256-bitowego, czyli 32 znaków.
        [Required]
        [MinLength(32)]
        public string Key { get; init; } = string.Empty;

        // Kto wystawił token (claim iss) - token innego wystawcy zostanie odrzucony.
        [Required]
        public string Issuer { get; init; } = string.Empty;

        // Dla kogo jest token (claim aud) - chroni przed użyciem tokenu z innej aplikacji.
        [Required]
        public string Audience { get; init; } = string.Empty;

        // Czas ważności tokenu w minutach, od 1 minuty do doby.
        [Range(1, 1440)]
        public int ExpiresMinutes { get; init; } = 60;
    }
}
