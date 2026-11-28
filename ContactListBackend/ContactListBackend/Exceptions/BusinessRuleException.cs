namespace ContactListBackend.Exceptions
{
    // Dane łamią regułę biznesową (np. podkategoria do złej kategorii) - handler zwraca 400.
    public class BusinessRuleException(string message) : Exception(message);
}
