using Microsoft.AspNetCore.Mvc;
using ContactListBackend.Dtos;
using ContactListBackend.Services;

namespace ContactListBackend.Controllers
{
    [ApiController]
    [Route("api/business-subcategories")]
    public class BusinessSubCategoriesController(IBusinessSubCategoryService businessSubCategoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<BusinessSubCategoryDto>>> GetAll() =>
            Ok(await businessSubCategoryService.GetAllAsync());
    }
}
