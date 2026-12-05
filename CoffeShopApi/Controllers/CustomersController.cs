using CoffeShopApi.DTO;
using CoffeShopApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoffeShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomersController (ICustomerService customerService)
        {
            _service = customerService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cus = await _service.GetAllAsync();
            return Ok(cus);

        }
        
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _service.GetByIdAsync(id);
            return customer == null
                ? NotFound($"Customer with id {id} was not found.")
                : Ok(customer);
        }

        [HttpGet("phone/{phone}")]
        public async Task<IActionResult> GetByPhone(string phone)
        {
            var customer = await _service.GetByPhoneAsync(phone);
            return customer == null
                ? NotFound($"No customer found with phone '{phone}'.")
                : Ok(customer);
        }

        
        [HttpGet("top")]
        public async Task<IActionResult> GetTop([FromQuery] int count = 5)
        {
            if (count <= 0)
                return BadRequest("'count' must be greater than 0.");

            return Ok(await _service.GetTopAsync(count));
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerDto dto)
        {

            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCustomerDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            return updated == null
                    ? NotFound($"Customer with id {id} was not found.")
                    : Ok(updated);
        }

        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            return success
                ? NoContent()
                : NotFound($"Customer with id {id} was not found.");
        }

        [HttpPost("{id:int}/add-points")]
        public async Task<IActionResult> AddPoints(int id, AddPointsDto dto)
        {
            var customer = await _service.AddPointsAsync(id, dto);
            return customer == null
                ? NotFound($"Customer with id {id} was not found.")
                : Ok(customer);
        }

        [HttpPost("{id:int}/redeem")]
        public async Task<IActionResult> Redeem(int id, RedeemPointsDto dto)
        {
            var customer = await _service.RedeemPointsAsync(id, dto);
            return customer == null
                    ? NotFound($"Customer with id {id} was not found.")
                    : Ok(customer);
        }
    }
}
