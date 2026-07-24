using TramitesMunicipales.API.Domain.Entities;

namespace TramitesMunicipales.API.Infrastructure;

public interface ISolicitudRepository
{
    Task<Solicitud?> GetByIdAsync(int id);
    Task<(IEnumerable<Solicitud> Items, int TotalCount)> GetPagedAsync(int page, int size);
    Task AddAsync(Solicitud solicitud);
    Task UpdateAsync(Solicitud solicitud);
    Task SaveChangesAsync();
}
