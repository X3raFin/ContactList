using ContactListBackend.Enums;
using ContactListBackend.Dtos;

namespace ContactListBackend.Services
{
    public interface IContactService
    {
        Task<PagedResultDto<ContactListItemDto>> GetPageAsync(PaginationQueryDto query);
        Task<ContactDetailsDto?> GetByIdAsync(long id);
        Task<ContactOperationResult> CreateAsync(CreateContactDto dto);
        Task<ContactOperationStatus> UpdateAsync(long id, UpdateContactDto dto);
        Task<bool> DeleteAsync(long id);
    }
}
