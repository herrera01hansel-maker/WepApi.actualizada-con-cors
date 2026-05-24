using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApi.Business.DTOs;
using WebApi.Business.Interfaces;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeasonsController : ControllerBase
    {
        private readonly ISeasonService _seasonService;
        public SeasonsController(ISeasonService seasonService) { _seasonService = seasonService; }

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _seasonService.GetAllAsync());
        [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) => Ok(await _seasonService.GetByIdAsync(id));
        [HttpPost] public async Task<IActionResult> Create([FromBody] SeasonDto dto) => Ok(await _seasonService.CreateAsync(dto));
        [HttpPut("{id}")] public async Task<IActionResult> Update(int id, [FromBody] SeasonDto dto) => Ok(await _seasonService.UpdateAsync(id, dto));
        [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => Ok(await _seasonService.DeleteAsync(id));
    }
}