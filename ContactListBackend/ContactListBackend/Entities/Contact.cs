namespace ContactListBackend.Entities
{
    public class Contact
    {
        public long Id { get; set; }
        public required string Name {  get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public string PasswordHash { get; set; } = null!;
        public required int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public int? BusinessSubCategoryId { get; set; }
        public BusinessSubCategory? BusinessSubCategory { get; set; }
        public string? OtherCategory { get; set; }
        public required string PhoneNumber { get; set; }
        public required DateOnly DateOfBirth { get; set; }
    }
}
