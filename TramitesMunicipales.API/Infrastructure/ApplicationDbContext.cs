using Microsoft.EntityFrameworkCore;
using TramitesMunicipales.API.Domain.Entities;

namespace TramitesMunicipales.API.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Solicitud>()
            .HasQueryFilter(s => !s.IsDeleted);

        modelBuilder.Entity<Solicitud>()
            .HasIndex(s => s.Ciudadano);

        modelBuilder.Entity<Solicitud>()
            .Property(s => s.Ciudadano)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Solicitud>()
            .Property(s => s.Descripcion)
            .HasMaxLength(500)
            .IsRequired();
    }
}
