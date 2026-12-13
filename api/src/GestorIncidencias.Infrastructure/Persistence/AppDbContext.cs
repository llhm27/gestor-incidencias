using GestorIncidencias.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestorIncidencias.Infrastructure.Persistence;

/// <summary>
/// Contexto de Entity Framework Core sobre una base SQLite (archivo incidencias.db).
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Incidencia> Incidencias => Set<Incidencia>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Incidencia>(entidad =>
        {
            entidad.ToTable("Incidencias");
            entidad.HasKey(i => i.Id);
            entidad.Property(i => i.Titulo).IsRequired().HasMaxLength(Incidencia.TituloMaximo);
            entidad.Property(i => i.Descripcion).IsRequired().HasMaxLength(Incidencia.DescripcionMaxima);
            // El estado se guarda como texto ("Abierta" / "Resuelta") para que la base sea legible.
            entidad.Property(i => i.Estado).IsRequired().HasConversion<string>().HasMaxLength(20);
            entidad.Property(i => i.FechaCreacion).IsRequired();
            entidad.Property(i => i.FechaActualizacion).IsRequired();
        });

        modelBuilder.Entity<Usuario>(entidad =>
        {
            entidad.ToTable("Usuarios");
            entidad.HasKey(u => u.Id);
            entidad.Property(u => u.NombreUsuario).IsRequired().HasMaxLength(50);
            entidad.HasIndex(u => u.NombreUsuario).IsUnique();
            entidad.Property(u => u.PasswordHash).IsRequired();
            entidad.Property(u => u.PasswordSalt).IsRequired();
        });
    }
}
