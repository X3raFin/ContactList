using ContactListBackend.Dtos;

namespace ContactListBackend.Services
{
    public interface IContactService
    {
        Task<PagedResultDto<ContactListItemDto>> GetPageAsync(PaginationQueryDto query);
        Task<ContactDetailsDto> GetByIdAsync(long id);
        Task<ContactDetailsDto> CreateAsync(CreateContactDto dto);
        Task UpdateAsync(long id, UpdateContactDto dto);
        Task DeleteAsync(long id);
    }
}
