using Gestion_Empleados_SJ.Api.Responses;
using Gestion_Empleados_SJ.Application.Departamentos.Commands.CrearDepartamento;
using Gestion_Empleados_SJ.Application.Departamentos.DTOs;
using Gestion_Empleados_SJ.Application.Departamentos.Queries.ObtenerDepartamentos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_Empleados_SJ.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartamentosController : ControllerBase
    {
        private readonly ObtenerDepartamentosHandler _obtenerHandler;
        private readonly CrearDepartamentosHandler _crearHandler;

        public DepartamentosController(ObtenerDepartamentosHandler obtenerHandler, CrearDepartamentosHandler crearHandler)
        {
            _obtenerHandler = obtenerHandler;
            _crearHandler = crearHandler;
        }

        //GET: api/Departamentos
        [HttpGet]

        public async Task<IActionResult> ObtenerTodosDepartamentos()
        {
            var departamentos = await _obtenerHandler.Handle();

            var respuesta = ApiResponse<DepartamentoDTo>.Success(
                "Departamentos consultados correctamente",
                StatusCodes.Status200OK,
                departamentos
                );
            return Ok(respuesta);

        }
        //Post: api/Departamento
        [HttpPost]
        public async Task<IActionResult> Crear(
            CrearDepartamentosCommand command)
        {
            var id = await _crearHandler.Handle(command);

            var respuesta = ApiResponse<Object>.Success(
                "Departamento creado correctamente",
                StatusCodes.Status201Created,
                new[] { new { id } }
            );

            return StatusCode(
                StatusCodes.Status201Created,
                respuesta
                );


        }
     
      }
   }


      
        
           
        
