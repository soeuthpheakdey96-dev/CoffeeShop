using CoffeShopApi.DTO;
using CoffeShopApi.model;
using CoffeShopApi.Service;
using Microsoft.AspNetCore.Mvc;

namespace CoffeShopApi.Controllers
{
    [ApiController]
    [Route("api/suppliers")]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _service;

        public SuppliersController(ISupplierService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Suppliers>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Suppliers>> GetById(int id)
        {
            return Ok(await _service.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<Suppliers>> Create(CreateSupplierDto dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Suppliers>> Update(int id, UpdateSupplierDto dto)
        {
            return Ok(await _service.UpdateAsync(id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = $"Supplier with id {id} was deleted successfully." });
        }

        [HttpGet("type/{supplyType}")]
        public async Task<ActionResult<List<Suppliers>>> GetByType(string supplyType)
        {
            return Ok(await _service.GetBySupplyTypeAsync(supplyType));
        }

        [HttpGet("active")]
        public async Task<ActionResult<List<Suppliers>>> GetActive()
        {
            return Ok(await _service.GetActiveAsync());
        }

        [HttpGet("report")]
        public async Task<ActionResult<List<SupplierReportDto>>> GetRpportSupply()
        {
            return Ok(await _service.GetReportAsync());
        }
    }
}