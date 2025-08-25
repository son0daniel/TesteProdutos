using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Produtos.Models.DTOs;
using Produtos.Services.Products;

namespace Produtos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProduct _product;
        public ProductsController(IProduct product)
        {
            _product = product;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ProductResponse[]), StatusCodes.Status200OK)]
        public async Task<IActionResult> ListAllProducts()
        {
            var products = await _product.ListAllProducts();
            return Ok(products);
        }

        [HttpGet]
        [Route("{uid:guid}")]
        [ProducesResponseType(typeof(ProductResponse),StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductByUid(string uid)
        {
            var product = await _product.GetProductByUid(uid);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateProduct([FromBody] ProductRequest productRequest)
        {
            var product = await _product.CreateProduct(productRequest);

            if (product == null)
                return BadRequest();

            return Ok(product);
        }
    }
}
