using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApi.Business.DTOs;
using WebApi.Business.Interfaces;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GendersController : ControllerBase
    {
        private readonly IGenderService _genderService;
        public GendersController(IGenderService genderService) { _genderService = genderService; }

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _genderService.GetAllAsync());
        [HttpPost] public async Task<IActionResult> Create([FromBody] GenderDto dto) => Ok(await _genderService.CreateAsync(dto));
        [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => Ok(await _genderService.DeleteAsync(id));
    }
}