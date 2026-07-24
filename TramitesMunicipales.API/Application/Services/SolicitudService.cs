using TramitesMunicipales.API.Application.Dtos;
using TramitesMunicipales.API.Domain.Entities;
using TramitesMunicipales.API.Domain.Enums;
using TramitesMunicipales.API.Infrastructure;

namespace TramitesMunicipales.API.Application.Services
{
    public class SolicitudService : ISolicitudService
    {
        private readonly ISolicitudRepository _repository;

        public SolicitudService(ISolicitudRepository repository)
        {
            _repository = repository;
        }
        public async Task<Solicitud> RegistrarAsync(CreateSolicitudDto dto)
        {
            var solicitud = new Solicitud
            {
                Ciudadano = dto.Ciudadano,
                Tipo = dto.Tipo,
                Descripcion = dto.Descripcion,
                Prioridad = dto.Prioridad
            };

            await _repository.AddAsync(solicitud);
            await _repository.SaveChangesAsync();
            return solicitud;
        }

        public async Task<(IEnumerable<Solicitud> Items, int TotalCount)> ObtenerPaginadoAsync(int page, int size)
        {
            return await _repository.GetPagedAsync(page, size);
        }

        public async Task<Solicitud?> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Solicitud> EditarAsync(int id, UpdateSolicitudDto dto)
        {
            var solicitud = await _repository.GetByIdAsync(id);
            if (solicitud == null)
                throw new KeyNotFoundException($"La solicitud con ID {id} no existe.");

            if (solicitud.Estado != dto.Estado)
            {
                if (!ValidarTransicion(solicitud.Estado, dto.Estado))
                {
                    throw new InvalidOperationException($"Transición de estado inválida de '{solicitud.Estado}' a '{dto.Estado}'.");
                }
                solicitud.Estado = dto.Estado;
            }

            solicitud.Descripcion = dto.Descripcion;
            solicitud.Prioridad = dto.Prioridad;

            await _repository.UpdateAsync(solicitud);
            await _repository.SaveChangesAsync();
            return solicitud;
        }

        public async Task<bool> EliminarLogicoAsync(int id)
        {
            var solicitud = await _repository.GetByIdAsync(id);
            if (solicitud == null) return false;

            solicitud.IsDeleted = true;
            await _repository.UpdateAsync(solicitud);
            await _repository.SaveChangesAsync();
            return true;
        }

        private bool ValidarTransicion(TramiteEstado actual, TramiteEstado nuevo) => actual switch
        {
            TramiteEstado.Registrado => nuevo == TramiteEstado.EnRevision || nuevo == TramiteEstado.Rechazado,
            TramiteEstado.EnRevision => nuevo == TramiteEstado.EnProceso,
            TramiteEstado.EnProceso => nuevo == TramiteEstado.Resuelto || nuevo == TramiteEstado.Rechazado,
            _ => false
        };
    }
}
