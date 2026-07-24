using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TramitesMunicipales.API.Application.Dtos;
using TramitesMunicipales.API.Application.Services;

namespace TramitesMunicipales.API.Controllers
{
    [ApiController]
    [Route("api/solicitudes")]
    public class SolicitudesController : ControllerBase
    {
        private readonly ISolicitudService _service;
        private readonly IValidator<CreateSolicitudDto> _createValidator;

        public SolicitudesController(ISolicitudService service, IValidator<CreateSolicitudDto> createValidator)
        {
            _service = service;
            _createValidator = createValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] CreateSolicitudDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            }

            var resultado = await _service.RegistrarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = resultado.Id }, resultado);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var (items, totalCount) = await _service.ObtenerPaginadoAsync(page, size);
            return Ok(new { TotalCount = totalCount, Page = page, Size = size, Items = items });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var solicitud = await _service.ObtenerPorIdAsync(id);
            if (solicitud == null) return NotFound(new { Message = "Solicitud no encontrada." });
            return Ok(solicitud);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, [FromBody] UpdateSolicitudDto dto)
        {
            try
            {
                var resultado = await _service.EditarAsync(id, dto);
                return Ok(resultado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarLogicoAsync(id);
            if (!eliminado) return NotFound(new { Message = "Solicitud no encontrada." });
            return NoContent();
        }
    }
}
