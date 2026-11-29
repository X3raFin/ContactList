namespace ContactListBackend.Dtos
{
    public record AuthUserDto(string Id, string Name, string Email, DateTime ExpiresAt);
}
