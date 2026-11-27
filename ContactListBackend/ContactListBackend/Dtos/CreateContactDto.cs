using System.ComponentModel.DataAnnotations;

namespace ContactListBackend.Dtos
{
    public class CreateContactDto : ContactWriteDto
    {
        [Required]
        [RegularExpression(PasswordPattern, ErrorMessage = PasswordMessage)]
        public string Password { get; init; } = string.Empty;
    }
}
