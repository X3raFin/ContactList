using System.ComponentModel.DataAnnotations;

namespace ContactListBackend.Dtos
{
    // Parametry stronicowania z query stringu, np. ?page=2&pageSize=20.
    // Domyślnie pierwsza strona po 20 rekordów, maksymalnie 100 na stronę.
    public class PaginationQueryDto
    {
        [Range(1, int.MaxValue)]
        public int Page { get; init; } = 1;

        [Range(1, 100)]
        public int PageSize { get; init; } = 20;
    }
}
