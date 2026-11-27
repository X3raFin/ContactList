using ContactListBackend.Dtos;

namespace ContactListBackend.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync();
    }
}
