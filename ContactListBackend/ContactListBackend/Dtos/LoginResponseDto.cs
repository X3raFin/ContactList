namespace ContactListBackend.Dtos
{
    // Token oraz data jego wygaśnięcia (UTC), żeby frontend wiedział, kiedy wylogować użytkownika
    // bez dekodowania tokenu. Zwracanie czasu ważności razem z tokenem to standard (np. expires_in w OAuth 2.0).
    public record LoginResponseDto(string AccessToken, DateTime ExpiresAt);
}
