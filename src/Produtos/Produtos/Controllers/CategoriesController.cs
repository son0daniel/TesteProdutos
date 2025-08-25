using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Produtos.Models.DTOs;
using Produtos.Services.Category;

namespace Produtos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategory _category;
        public CategoriesController(ICategory category)
        {
            _category = category;
        }

        [HttpGet]
        [ProducesResponseType(typeof(CategoryDto[]), StatusCodes.Status200OK)]
        public async Task<IActionResult> ListAllCategories()
        {
            var categories = await _category.GetCategories();
            return Ok(categories);
        }
    }
}
