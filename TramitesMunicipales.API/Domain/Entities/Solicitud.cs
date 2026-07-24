using TramitesMunicipales.API.Domain.Enums;

namespace TramitesMunicipales.API.Domain.Entities;

public class Solicitud
{
    public int Id { get; set; }
    public string Ciudadano { get; set; } = string.Empty;
    public TramiteTipo Tipo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public TramiteEstado Estado { get; set; } = TramiteEstado.Registrado;
    public TramitePrioridad Prioridad { get; set; }
    public bool IsDeleted { get; set; } = false;
}
