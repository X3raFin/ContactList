using System.ComponentModel.DataAnnotations;

namespace ContactListBackend.Dtos
{
    // Dane do edycji kontaktu - hasło jest opcjonalne, puste pole pozostawia dotychczasowe hasło.
    public class UpdateContactDto : ContactWriteDto
    {
        [RegularExpression(PasswordPattern, ErrorMessage = PasswordMessage)]
        public string? Password { get; init; }
    }
}
