using Moq;
using TramitesMunicipales.API.Application.Dtos;
using TramitesMunicipales.API.Application.Services;
using TramitesMunicipales.API.Domain.Entities;
using TramitesMunicipales.API.Domain.Enums;
using TramitesMunicipales.API.Infrastructure;

namespace TramitesMunicipales.Tests.Unit.Application
{
    public class SolicitudServiceTests
    {
        private readonly Mock<ISolicitudRepository> _repositoryMock;
        private readonly SolicitudService _service;

        public SolicitudServiceTests()
        {
            _repositoryMock = new Mock<ISolicitudRepository>();
            _service = new SolicitudService(_repositoryMock.Object);
        }

        [Fact]
        public async Task EditarAsync_DeberiaLanzarInvalidOperationException_CuandoTransicionDeEstadoEsInvalida()
        {
            // Arrange
            var solicitudExistente = new Solicitud
            {
                Id = 1,
                Ciudadano = "Carlos Mamani",
                Estado = TramiteEstado.Registrado
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(solicitudExistente);

            var dtoInvalido = new UpdateSolicitudDto
            {
                Descripcion = "Solicitud de prueba técnica",
                Prioridad = TramitePrioridad.Media,
                Estado = TramiteEstado.Resuelto
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.EditarAsync(1, dtoInvalido)
            );

            Assert.Contains("Transición de estado inválida", exception.Message);
        }
    }
}
