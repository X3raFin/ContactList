using System.ComponentModel.DataAnnotations;

namespace ContactListBackend.Dtos
{
    // Dane do utworzenia kontaktu - hasło jest wymagane.
    public class CreateContactDto : ContactWriteDto
    {
        [Required]
        [RegularExpression(PasswordPattern, ErrorMessage = PasswordMessage)]
        public string Password { get; init; } = string.Empty;
    }
}
