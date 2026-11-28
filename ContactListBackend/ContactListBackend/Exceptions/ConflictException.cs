namespace ContactListBackend.Exceptions
{
    // Dane kolidują z tym, co już jest w bazie (np. zajęty email) - handler zwraca 409.
    public class ConflictException(string message) : Exception(message);
}
