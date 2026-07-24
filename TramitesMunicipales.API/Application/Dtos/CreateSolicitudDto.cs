using TramitesMunicipales.API.Domain.Enums;

namespace TramitesMunicipales.API.Application.Dtos;

public class CreateSolicitudDto
{
    public string Ciudadano { get; set; } = string.Empty;
    public TramiteTipo Tipo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public TramitePrioridad Prioridad { get; set; }
}
