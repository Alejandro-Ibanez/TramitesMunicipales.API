using Microsoft.EntityFrameworkCore;
using TramitesMunicipales.API.Domain.Entities;
using TramitesMunicipales.API.Infrastructure;

namespace TramitesMunicipales.Tests.Integration.Infrastructure
{
    public class SolicitudRepositoryTests
    {
        private DbContextOptions<ApplicationDbContext> CreateNewContextOptions()
        {
            return new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        [Fact]
        public async Task GetPagedAsync_DeberiaAplicarFiltroGlobal_Y_OmitirRegistrosConBorradoLogico()
        {
            // Arrange
            var options = CreateNewContextOptions();
            using var context = new ApplicationDbContext(options);

            context.Solicitudes.AddRange(
                new Solicitud { Id = 1, Ciudadano = "Ciudadano Activo", IsDeleted = false },
                new Solicitud { Id = 2, Ciudadano = "Ciudadano Eliminado", IsDeleted = true }
            );
            await context.SaveChangesAsync();

            var repository = new SolicitudRepository(context);

            // Act
            var (items, totalCount) = await repository.GetPagedAsync(page: 1, size: 10);

            // Assert
            Assert.Single(items);
            Assert.Equal(1, totalCount);
            Assert.Equal("Ciudadano Activo", items.First().Ciudadano);
        }
    }
}
