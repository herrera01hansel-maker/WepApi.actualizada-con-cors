using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApi.Business.DTOs;
using WebApi.Business.Interfaces;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SizesController : ControllerBase
    {
        private readonly ISizeService _sizeService;

        public SizesController(ISizeService sizeService)
        {
            _sizeService = sizeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _sizeService.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _sizeService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SizeDto sizeDto)
        {
            var response = await _sizeService.CreateAsync(sizeDto);
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SizeDto sizeDto)
        {
            var response = await _sizeService.UpdateAsync(id, sizeDto);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _sizeService.DeleteAsync(id);
            return Ok(response);
        }
    }
}