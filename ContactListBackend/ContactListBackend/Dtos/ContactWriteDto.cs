using System.ComponentModel.DataAnnotations;

namespace ContactListBackend.Dtos
{
    public abstract class ContactWriteDto
    {
        protected const string PasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,20}$";
        protected const string PasswordMessage =
            "Hasło musi mieć 8-20 znaków, małą i wielką literę, cyfrę oraz znak specjalny.";

        [Required]
        [MaxLength(20)]
        public string Name { get; init; } = string.Empty;

        [Required]
        [MaxLength(25)]
        public string LastName { get; init; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(40)]
        public string Email { get; init; } = string.Empty;

        [Required]
        [Phone]
        [MaxLength(20)]
        public string PhoneNumber { get; init; } = string.Empty;

        [Required]
        public DateOnly? DateOfBirth { get; init; }

        [Range(1, int.MaxValue, ErrorMessage = "Wybierz kategorię.")]
        public int CategoryId { get; init; }

        [Range(1, int.MaxValue, ErrorMessage = "Wybierz poprawną podkategorię.")]
        public int? BusinessSubCategoryId { get; init; }

        [MaxLength(20)]
        public string? OtherCategory { get; init; }
    }
}
