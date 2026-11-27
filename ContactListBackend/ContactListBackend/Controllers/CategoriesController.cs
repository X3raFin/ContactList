using Microsoft.AspNetCore.Mvc;
using ContactListBackend.Dtos;
using ContactListBackend.Services;

namespace ContactListBackend.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController(ICategoryService categoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll() =>
            Ok(await categoryService.GetAllAsync());
    }
}
