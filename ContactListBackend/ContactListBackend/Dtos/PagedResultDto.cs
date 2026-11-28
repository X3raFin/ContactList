namespace ContactListBackend.Dtos
{
    // Jedna strona wyników wraz z informacją, ile jest wszystkich rekordów i stron,
    // dzięki czemu frontend nie potrzebuje osobnego zapytania o liczbę stron.
    public record PagedResultDto<T>(
        List<T> Items,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages);
}
