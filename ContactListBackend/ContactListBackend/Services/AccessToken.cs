namespace ContactListBackend.Services
{
    // Wewnętrzny wynik TokenService - nie jest DTO i nigdy nie trafia do odpowiedzi HTTP.
    public record AccessToken(string Token, DateTime ExpiresAt);
}
