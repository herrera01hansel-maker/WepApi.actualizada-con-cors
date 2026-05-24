using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.Business.Interfaces;
using WebAPI.Business.DTOs;
using WebAPI.Core.Common;

namespace WebAPI.clothing_store.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly ICategoryService _WarehouseService;

        //constructor del controlador
        //inyeccion de dependencias de CategoryService
        public categoriesController(ICategoryService WarehouseService)
        {
            _WarhouseService = WarehouseService;
        }


        //EndPoints
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var serviceResponse = await _WarehouseService.GetAllAsync();

            if (serviceResponse.IsSuccess)
            {
                //mapeo de los datos recibidos a la estructura del Dto a enviar
                // en este caso mapear la estructura Category a CategoryDto usando LinQ
                var categoriesDtoCollection = serviceResponse.Data.Select(c => new CategoryDto
                {
                    Id = c.Id,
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


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            //validar que el Id cumpla con el formato esperado
            if (id <= 0 || id == null)
            {
                var response = new UnsuccessfulResponseDto()
                {
                    code = "400",
                    Message = "Id proporcionado debe ser mayor a 0",
                    Details = new { info = "Error en el formato de valor enviado" }
                };
                return BadRequest(response);
            }

            var serviceRespon = await _categoryService.GetByIdAsync(id);

            if (serviceRespon.IsSuccess)
            {
                //mapeo del Dto de la categoria recibida
                var categoryDto = new CategoryDto
                {
                    Id = serviceRespon.Data!.Id,
                    Name = serviceRespon.Data!.CategoryName,
                    Description = serviceRespon.Data!.Description

                };

                return Ok(categoryDto);
            }

            switch (serviceRespon.MessageCodes)
            {
                case MessageCodes.NotFound:
                    var unsuccessfulResponse = new UnsuccessfulResponseDto
                    {
                        code = "400",
                        Message = "No se encontro una categoria asociada al Id proporcionado",
                        Details = new { info = serviceRespon.Message ?? "No se encontro el recurso solicitado" }


                    };
                    return BadRequest(unsuccessfulResponse);
                default:
                    unsuccessfulResponse = new UnsuccessfulResponseDto
                    {
                        code = "400",
                        Message = "Ocurrio un error",
                        Details = new { info = serviceRespon.Message ?? "Error interno no esperado" }

                    };
                    return StatusCode(500, unsuccessfulResponse);
            }


        }

        [HttpGet("byname/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var unSuccessfulResponse = new UnsuccessfulResponseDto();

            if (string.IsNullOrEmpty(name))
            {
                unSuccessfulResponse.code = "400";
                unSuccessfulResponse.Message = "El dato proporcionado no es valido";
                unSuccessfulResponse.Details = new { Error = "El name no puede ser nulo o vacio" };
                return BadRequest(unSuccessfulResponse);

            }

            var serviceResponse = await _categoryService.GetByNameAsync(name);

            if (serviceResponse.IsSuccess)
            {
                var categoryDto = new CategoryDto
                {
                    Id = serviceResponse.Data!.Id,
                    Name = serviceResponse.Data.CategoryName,
                    Description = serviceResponse.Data.Description,


                };
                return Ok(categoryDto);
            }

            switch (serviceResponse.MessageCodes)
            {
                case MessageCodes.NotFound:
                    unSuccessfulResponse.code = "404";
                    unSuccessfulResponse.Message = serviceResponse.Message ?? "no se encontro categoria asociada";
                    unSuccessfulResponse.Details = new { Error = "No hay registro asociado al valor de name" };

                    return NotFound(unSuccessfulResponse);

                default:

                    unSuccessfulResponse.code = "500";
                    unSuccessfulResponse.Message = serviceResponse.Message ?? "Ocurrio un error inesperado";
                    return StatusCode(500, unSuccessfulResponse);



            }

        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] CreateCategoryDto categoryDto)
        {
            var serviceResponse = await _categoryService.CreateAsync(categoryDto);
            if (serviceResponse.IsSuccess && serviceResponse.Data != null)
            {
                var newCategoryDto = new CategoryDto
                {
                    Id = serviceResponse.Data.Id,
                    Name = serviceResponse.Data.CategoryName,
                    Description = serviceResponse.Data.Description,

                };
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newCategoryDto.Id },
                    newCategoryDto

                    );

            }

            var unSuccessfulResponse = new UnsuccessfulResponseDto();

            switch (serviceResponse.MessageCodes)
            {
                case MessageCodes.ErrorValidation:
                    unSuccessfulResponse.code = "400";
                    unSuccessfulResponse.Message = "El nombre de la categoria ya existe";
                    unSuccessfulResponse.Details = new { info = "No se puede duplicar un nombre de categoria" };
                    return BadRequest(unSuccessfulResponse);



                default:
                    unSuccessfulResponse.code = "500";
                    unSuccessfulResponse.Message = "ocurrio un error inesperado";
                    unSuccessfulResponse.Details = new { info = serviceResponse.Message ?? "Error interno inesperado" };
                    return BadRequest(unSuccessfulResponse);
            }



        }
    }


}
}
