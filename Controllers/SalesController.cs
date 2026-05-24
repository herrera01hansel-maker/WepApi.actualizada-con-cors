using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApi.Business.DTOs;
using WebApi.Business.Interfaces;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _saleService;
        public SalesController(ISaleService saleService) { _saleService = saleService; }

        [HttpPost("Venta")]
        public async Task<IActionResult> Vender([FromBody] SaleDto saleDto)
        {
            var res = await _saleService.CreateSaleAsync(saleDto);
            return Ok(new { mensaje = "¡Venta exitosa!", filas = res });
        }

        [HttpPost("Compra")]
        public async Task<IActionResult> Comprar([FromBody] SaleDto purchaseDto)
        {
            var res = await _saleService.CreatePurchaseAsync(purchaseDto);
            return Ok(new { mensaje = "¡Compra registrada y stock aumentado!", filas = res });
        }
    }
}