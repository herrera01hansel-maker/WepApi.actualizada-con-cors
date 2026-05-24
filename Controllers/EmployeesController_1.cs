using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.Business.Interfaces;
using WebAPI.Business.DTOs;
using WebAPI.Core.Common;

namespace WebAPI.clothing_store.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private ICategoryService? employeesService;

        //constructor del controlador
        //inyeccion de dependencias de CategoryService
        public EmployeesController(IEmployeesService EmployeesService)
        {
            _categoryService = employeesService;
        }


        //EndPoints
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var serviceResponse = await _categoryService.GetAllAsync();

            if (serviceResponse.IsSuccess)
            {
                //mapeo de los datos recibidos a la estructura del Dto a enviar
                // en este caso mapear la estructura Category a CategoryDto usando LinQ
                var categoriesDtoCollection = serviceResponse.Data.Select(c => new CategoryDto
                {
                    CategoryId = c.CategoryId,
                    Name = c.CategoryName,
                    Description = c.Description,

                });

                //preparamos la respuesta ApiResponse
                var apiResponse = new ApiResponse<IEnumerable<CategoryDto>>
                {

                    Data = categoriesDtoCollection,
                    Meta = new { totalAmount = categoriesDtoCollection.Count(), message = serviceResponse.Message }
                };

                return Ok(apiResponse);
            }
            var UnsuccessfulResponse = new UnsuccessfulResponseDto();

            switch (serviceResponse.MessageCodes)
            {
                case MessageCodes.NoData:
                    UnsuccessfulResponse.code = "200";
                    UnsuccessfulResponse.Message = "No se encontraron registros";
                    UnsuccessfulResponse.Details = new { info = "Temporalmente no hay registros en la BD" };

                    return Ok(UnsuccessfulResponse);



                default:

                    UnsuccessfulResponse.code = "500";
                    UnsuccessfulResponse.Message = "Ocurrio un Error Inesperado";
                    UnsuccessfulResponse.Details = new { info = "Error interno de la aplicacion" };

                    return StatusCode(500, UnsuccessfulResponse);
            }



        }
    }
}
