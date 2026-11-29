namespace ContactListBackend.Services
{
    public interface IAuthCookieService
    {
        void AppendAccessToken(HttpResponse response, string token, DateTime expiresAt);
        void DeleteAccessToken(HttpResponse response);
    }
}
