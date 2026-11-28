using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ContactListBackend.Configuration;
using ContactListBackend.Dtos;
using ContactListBackend.Entities;

namespace ContactListBackend.Services
{
    public class TokenService(IOptions<JwtOptions> jwtOptions) : ITokenService
    {
        private readonly JwtOptions options = jwtOptions.Value;

        public LoginResponseDto CreateToken(Contact contact)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(options.ExpiresMinutes);
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key));

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = options.Issuer,
                Audience = options.Audience,
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Sub, contact.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, contact.Email),
                    new Claim(JwtRegisteredClaimNames.Name, $"{contact.Name} {contact.LastName}"),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                ])
            };

            // JsonWebTokenHandler to aktualna biblioteka Microsoftu do JWT (zastępuje starszy JwtSecurityTokenHandler)
            // i ta sama, której JwtBearer używa do sprawdzania tokenów.
            var accessToken = new JsonWebTokenHandler().CreateToken(descriptor);
            return new LoginResponseDto(accessToken, expiresAt);
        }
    }
}
