using TramitesMunicipales.API.Domain.Enums;

namespace TramitesMunicipales.API.Application.Dtos;

public class UpdateSolicitudDto
{
    public string Descripcion { get; set; } = string.Empty;
    public TramiteEstado Estado { get; set; }
    public TramitePrioridad Prioridad { get; set; }
}
