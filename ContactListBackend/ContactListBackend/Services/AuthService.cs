using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using ContactListBackend.Data;
using ContactListBackend.Dtos;
using ContactListBackend.Entities;
using ContactListBackend.Exceptions;

namespace ContactListBackend.Services
{
    public class AuthService(
        AppDbContext db,
        IPasswordHasher<Contact> passwordHasher,
        ITokenService tokenService) : IAuthService
    {
        // Ten sam komunikat przy braku konta i złym haśle, żeby nie zdradzać, które emaile istnieją w bazie.
        private const string InvalidCredentialsMessage = "Nieprawidłowy email lub hasło.";

        public async Task<LoginResult> LoginAsync(LoginRequestDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var contact = await db.Contacts.FirstOrDefaultAsync(c => c.Email == email)
                ?? throw new UnauthorizedException(InvalidCredentialsMessage);

            // Hashuje podane hasło z solą z zapisanego hashu i porównuje wyniki w stałym czasie.
            // Parametr contact wymaga tylko interfejs - domyślna implementacja go nie używa.
            var result = passwordHasher.VerifyHashedPassword(contact, contact.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedException(InvalidCredentialsMessage);

            // Hasło poprawne, ale hash jest w starszym formacie - zapisujemy go od nowa w aktualnym.
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                contact.PasswordHash = passwordHasher.HashPassword(contact, dto.Password);
                await db.SaveChangesAsync();
            }

            var accessToken = tokenService.CreateToken(contact);
            var user = new AuthUserDto(
                contact.Id.ToString(),
                $"{contact.Name} {contact.LastName}",
                contact.Email,
                accessToken.ExpiresAt);

            return new LoginResult(accessToken, user);
        }

        public AuthUserDto GetCurrentUser(ClaimsPrincipal user)
        {
            var id = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var email = user.FindFirstValue(JwtRegisteredClaimNames.Email);
            var name = user.FindFirstValue(JwtRegisteredClaimNames.Name);
            var expiresAt = user.FindFirstValue(JwtRegisteredClaimNames.Exp);

            if (id is null || email is null || name is null || !long.TryParse(expiresAt, out var expiresAtSeconds))
                throw new UnauthorizedException("Sesja jest nieprawidłowa. Zaloguj się ponownie.");

            return new AuthUserDto(id, name, email, DateTimeOffset.FromUnixTimeSeconds(expiresAtSeconds).UtcDateTime);
        }
    }
}
