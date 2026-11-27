namespace ContactListBackend.Dtos
{
    public record ContactListItemDto(
        long Id,
        string Name,
        string LastName,
        string Email,
        string CategoryName);
}
