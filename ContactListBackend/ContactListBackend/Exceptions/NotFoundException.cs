namespace ContactListBackend.Exceptions
{
    // Zasób nie istnieje - handler zwraca 404. Własny wyjątek, bo wbudowane rzuca też .NET przy błędach w kodzie.
    // Komunikat trafia do Exception.Message, a handler zwraca go jako title.
    public class NotFoundException(string message) : Exception(message);
}
