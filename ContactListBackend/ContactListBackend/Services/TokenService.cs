using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ContactListBackend.Configuration;
using ContactListBackend.Entities;

namespace ContactListBackend.Services
{
    public class TokenService(IOptions<JwtOptions> jwtOptions) : ITokenService
    {
        // .Value wyjmuje z IOptions zapamiętany (singleton) obiekt JwtOptions; init w klasie i readonly tutaj
        // sprawiają, że ani ustawień, ani samego pola nie da się zmienić.
        private readonly JwtOptions options = jwtOptions.Value;

        public AccessToken CreateToken(Contact contact)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(options.ExpiresMinutes);
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key));

            // „Przepis” na token (jak Jwts.builder() w Javie): Issuer, Audience i Expires trafiają do payloadu
            // jako iss, aud i exp.
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = options.Issuer,
                Audience = options.Audience,
                Expires = expiresAt,
                // Instrukcja podpisu, nie claim: klucz zostaje na serwerze, a do tokenu trafia tylko "alg": "HS256"
                // w nagłówku i wynik podpisu, z którego nie da się odtworzyć klucza.
                SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
                // Claimy to pary nazwa + wartość: sub - id użytkownika, email i name - dane do wyświetlenia,
                // jti - unikalny identyfikator tokenu. Payload jest jawny, więc bez sekretów.
                Subject = new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Sub, contact.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, contact.Email),
                    new Claim(JwtRegisteredClaimNames.Name, $"{contact.Name} {contact.LastName}"),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                ])
            };

            // CreateToken składa nagłówek i payload, koduje je w Base64URL, liczy podpis HMAC i skleja nagłówek.payload.podpis.
            // JsonWebTokenHandler to aktualna biblioteka Microsoftu, której używa też JwtBearer do sprawdzania tokenów.
            var accessToken = new JsonWebTokenHandler().CreateToken(descriptor);
            return new AccessToken(accessToken, expiresAt);
        }
    }
}
