using ContactListBackend.Dtos;

namespace ContactListBackend.Services
{
    public interface IBusinessSubCategoryService
    {
        Task<List<BusinessSubCategoryDto>> GetAllAsync();
    }
}
