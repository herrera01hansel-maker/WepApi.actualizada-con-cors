using Microsoft.AspNetCore.Mvc;
using WebApi.Business.Interfaces;
using WebApi.Core.Entities;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _service;

        
        public SuppliersController(ISupplierService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            
            var data = await _service.GetAllSuppliersAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Supplier supplier)
        {
            
            var result = await _service.CreateSupplierAsync(supplier);

            if (result > 0)
            {
                return Ok("Supplier created successfully");
            }

            return BadRequest("Could not save the supplier");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
           
            var result = await _service.DeleteSupplierAsync(id);

            if (!result)
            {
                return NotFound("Supplier not found");
            }

            return Ok("Supplier deleted successfully");
        }
    }
}