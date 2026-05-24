using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using WebApi.Business.Interfaces;
using WebAPI.Business.DTOs;
using WebAPI.Core.Common;

namespace WebAPI.clothing_store.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class categoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        //constructor del controlador
        //inyeccion de dependencias de CategoryService
        public categoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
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
                var categoryDtoCollection = serviceResponse.Data.Select(c => new CategoryDto
                {
                    CategoryId = c.CategoryId,
                    Name = c.CategoryName,
                    Description = c.Description,

                });

                //preparamos la respuesta ApiResponse
                var apiResponse = new ApiResponse<IEnumerable<CategoryDto>>
                {

                    Data = categoryDtoCollection,
                    Meta = new { totalAmount = categoryDtoCollection.Count(), message = serviceResponse.Message }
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
                    // ¡Quitamos la máscara aquí!
                    UnsuccessfulResponse.Message = serviceResponse.Message ?? "Error oculto";
                    UnsuccessfulResponse.Details = new { info = "Filtro desactivado para depuración" };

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
                    CategoryId = serviceRespon.Data!.CategoryId,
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
                    CategoryId = serviceResponse.Data!.CategoryId,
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
                    CategoryId = serviceResponse.Data.CategoryId,
                    Name = serviceResponse.Data.CategoryName,
                    Description = serviceResponse.Data.Description,

                };
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newCategoryDto.CategoryId },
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