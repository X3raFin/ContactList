using ContactListBackend.Dtos;
using ContactListBackend.Entities;

namespace ContactListBackend.Services
{
    public interface ITokenService
    {
        LoginResponseDto CreateToken(Contact contact);
    }
}
