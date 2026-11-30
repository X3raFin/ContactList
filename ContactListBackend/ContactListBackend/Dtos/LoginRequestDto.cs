using System.ComponentModel.DataAnnotations;

namespace ContactListBackend.Dtos
{
    public class LoginRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; init; } = string.Empty;

        // Przy logowaniu nie sprawdzamy złożoności hasła - robimy to przy jego ustawianiu.
        // Tutaj liczy się tylko, czy hasło zgadza się z hashem w bazie.
        [Required]
        [MaxLength(128)]
        public string Password { get; init; } = string.Empty;
    }
}
