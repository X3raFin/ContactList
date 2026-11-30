using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ContactListBackend.Dtos;
using ContactListBackend.Services;

namespace ContactListBackend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService authService, IAuthCookieService authCookieService) : ControllerBase
    {
        // Serwis dopisuje do odpowiedzi nagłówek Set-Cookie z tokenem (HttpOnly), a odpowiedź wysyła framework.
        // W body zwracamy tylko dane użytkownika - token nie trafia do JavaScriptu.
        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<ActionResult<AuthUserDto>> Login(LoginRequestDto dto)
        {
            var result = await authService.LoginAsync(dto);
            // Response to właściwość ControllerBase - odpowiedź HTTP bieżącego żądania (jak HttpServletResponse).
            authCookieService.AppendAccessToken(Response, result.AccessToken.Token, result.AccessToken.ExpiresAt);
            return Ok(result.User);
        }

        // IActionResult, bo nie zwracamy danych, tylko 204; metoda synchroniczna, bo usunięcie ciasteczka to sam nagłówek.
        // JavaScript nie może usunąć ciasteczka HttpOnly, więc robi to serwer.
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            authCookieService.DeleteAccessToken(Response);
            return NoContent();
        }

        // Dane zalogowanego użytkownika z claimów tokenu; frontend pyta o nie przy starcie, bo nie widzi ciasteczka.
        // 200 - zalogowany, 401 - brak ważnego ciasteczka.
        [Authorize]
        [HttpGet("me")]
        public ActionResult<AuthUserDto> Me() => Ok(authService.GetCurrentUser(User));
    }
}
