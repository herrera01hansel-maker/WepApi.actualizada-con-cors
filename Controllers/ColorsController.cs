using Microsoft.AspNetCore.Mvc;
using WebApi.Business.Interfaces;
using WebApi.Core.Entities;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ColorsController : ControllerBase
    {
        private readonly IColorService _service;

        // Aquí conectamos el controlador con el servicio
        public ColorsController(IColorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var colors = await _service.GetAllColorsAsync();
            return Ok(colors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var color = await _service.GetColorByIdAsync(id);
            if (color == null) return NotFound("Color no encontrado");
            return Ok(color);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Color color)
        {
            await _service.CreateColorAsync(color);
            return Ok("Color creado exitosamente");
        }

        [HttpPut]
        public async Task<IActionResult> Update(Color color)
        {
            await _service.UpdateColorAsync(color);
            return Ok("Color actualizado");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteColorAsync(id);
            return Ok("Color eliminado");
        }
    }
}
