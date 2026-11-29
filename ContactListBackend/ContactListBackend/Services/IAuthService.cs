using System.Security.Claims;
using ContactListBackend.Dtos;

namespace ContactListBackend.Services
{
    // Zwykły serwis logowania, a nie odpowiednik SecurityContext ze Springa.
    // Dane zalogowanego użytkownika są w HttpContext.User, wypełnianym claimami z tokenu.
    public interface IAuthService
    {
        Task<LoginResult> LoginAsync(LoginRequestDto dto);
        AuthUserDto GetCurrentUser(ClaimsPrincipal user);
    }
}
