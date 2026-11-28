namespace ContactListBackend.Exceptions
{
    // Nieudane logowanie - handler zwraca 401.
    public class UnauthorizedException(string message) : Exception(message);
}
