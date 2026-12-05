using CoffeShopApi.DTO;
using CoffeShopApi.Service;
using Microsoft.AspNetCore.Mvc;

namespace CoffeShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _service.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product == null)
                return NotFound($"Product with id {id} was not found.");

            return Ok(product);
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetByCategory(string category)
        {
            var products = await _service.GetByCategoryAsync(category);

            if (products == null)
                return NotFound($"No products found in category {category}.");

            return Ok(products);
        }


        [HttpGet("price")]
        public async Task<IActionResult> GetByPriceRange([FromQuery] decimal min, [FromQuery] decimal max)
        {
            if (min < 0 || max < 0 || min > max)
                return BadRequest("Invalid price range. 'min' must be 0 or more and not greater than 'max'.");

            var products = await _service.GetByPriceRangeAsync(min, max);

            if (products == null)
                return NotFound($"No products found between {min} and {max}.");

            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            var created = await _service.AddAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (updated == null)
                return NotFound($"Product with id {id} was not found.");

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var del = await _service.DeleteAsync(id);

            if (!del)
                return NotFound($"Product with id {id} was not found.");

            return Ok(new
            {
                message = "Product deleted successfully.",
                deletedId = id
            });
        }
    }
}