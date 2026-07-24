using Microsoft.EntityFrameworkCore;
using TramitesMunicipales.API.Domain.Entities;

namespace TramitesMunicipales.API.Infrastructure;

public class SolicitudRepository : ISolicitudRepository
{
    private readonly ApplicationDbContext _context;

    public SolicitudRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(Solicitud solicitud)
    {
        await _context.Solicitudes.AddAsync(solicitud);
    }

    public async Task<Solicitud?> GetByIdAsync(int id)
    {
        return await _context.Solicitudes.FindAsync(id);
    }

    public async Task<(IEnumerable<Solicitud> Items, int TotalCount)> GetPagedAsync(int page, int size)
    {
        var query = _context.Solicitudes.AsQueryable();

        int totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(s => s.FechaRegistro)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Solicitud solicitud)
    {
        _context.Solicitudes.Update(solicitud);
        await Task.CompletedTask;
    }
}
