namespace ContactListBackend.Services
{
    public class AuthCookieService : IAuthCookieService
    {
        public const string CookieName = "access_token";
        private const string CookiePath = "/api";

        public void AppendAccessToken(HttpResponse response, string token, DateTime expiresAt)
        {
            var options = BaseOptions();
            options.Expires = expiresAt;
            // Tylko dopisuje nagłówek Set-Cookie; framework wyśle go razem z odpowiedzią po wyjściu z kontrolera.
            response.Cookies.Append(CookieName, token, options);
        }

        public void DeleteAccessToken(HttpResponse response)
        {
            response.Cookies.Delete(CookieName, BaseOptions());
        }

        // Wspólne opcje dla dodania i usunięcia - przeglądarka usunie ciasteczko tylko przy zgodnym Path i atrybutach.
        // Za każdym razem nowy obiekt CookieOptions (new() bierze typ z metody), bo Expires zmienia go w miejscu.
        private static CookieOptions BaseOptions() => new()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = CookiePath,
            IsEssential = true
        };
    }
}
