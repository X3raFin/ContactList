using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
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

            return tokenService.CreateToken(contact);
        }
    }
}
