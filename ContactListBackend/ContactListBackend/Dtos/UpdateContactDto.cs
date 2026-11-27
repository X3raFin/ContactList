using System.ComponentModel.DataAnnotations;

namespace ContactListBackend.Dtos
{
    public class UpdateContactDto : ContactWriteDto
    {
        [RegularExpression(PasswordPattern, ErrorMessage = PasswordMessage)]
        public string? Password { get; init; }
    }
}
