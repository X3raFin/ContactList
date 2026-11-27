namespace ContactListBackend.Dtos
{
    public record ContactDetailsDto(
        long Id,
        string Name,
        string LastName,
        string Email,
        string PhoneNumber,
        DateOnly DateOfBirth,
        int CategoryId,
        string CategoryName,
        int? BusinessSubCategoryId,
        string? BusinessSubCategoryName,
        string? OtherCategory);
}
