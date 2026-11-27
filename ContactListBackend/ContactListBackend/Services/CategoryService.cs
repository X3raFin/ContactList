using Microsoft.EntityFrameworkCore;
using ContactListBackend.Data;
using ContactListBackend.Dtos;

namespace ContactListBackend.Services
{
    public class CategoryService(AppDbContext db) : ICategoryService
    {
        public async Task<List<CategoryDto>> GetAllAsync() =>
            await db.Categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto(c.Id, c.Name))
                .ToListAsync();
    }
}
