using TramitesMunicipales.API.Application.Dtos;
using TramitesMunicipales.API.Domain.Entities;

namespace TramitesMunicipales.API.Application.Services
{
    public interface ISolicitudService
    {
        Task<Solicitud> RegistrarAsync(CreateSolicitudDto dto);
        Task<(IEnumerable<Solicitud> Items, int TotalCount)> ObtenerPaginadoAsync(int page, int size);
        Task<Solicitud?> ObtenerPorIdAsync(int id);
        Task<Solicitud> EditarAsync(int id, UpdateSolicitudDto dto);
        Task<bool> EliminarLogicoAsync(int id);
    }
}
