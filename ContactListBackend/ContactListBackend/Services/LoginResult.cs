using ContactListBackend.Dtos;

namespace ContactListBackend.Services
{
    // Wewnętrzny wynik logowania: token idzie do ciasteczka, a do body tylko User.
    public record LoginResult(AccessToken AccessToken, AuthUserDto User);
}
