using Microsoft.EntityFrameworkCore;
using ContactListBackend.Data;
using ContactListBackend.Dtos;

namespace ContactListBackend.Services
{
    public class BusinessSubCategoryService(AppDbContext db) : IBusinessSubCategoryService
    {
        public async Task<List<BusinessSubCategoryDto>> GetAllAsync() =>
            await db.BusinessSubCategories
                .OrderBy(s => s.Name)
                .Select(s => new BusinessSubCategoryDto(s.Id, s.Name))
                .ToListAsync();
    }
}
