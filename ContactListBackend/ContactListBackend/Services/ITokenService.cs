using ContactListBackend.Entities;

namespace ContactListBackend.Services
{
    public interface ITokenService
    {
        AccessToken CreateToken(Contact contact);
    }
}
