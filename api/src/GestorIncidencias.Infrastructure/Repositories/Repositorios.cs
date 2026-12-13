using GestorIncidencias.Application.Interfaces;
using GestorIncidencias.Domain.Entities;
using GestorIncidencias.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestorIncidencias.Infrastructure.Repositories;

public class IncidenciaRepository : IIncidenciaRepository
{
    private readonly AppDbContext _db;

    public IncidenciaRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Incidencia>> ObtenerTodasAsync(CancellationToken ct = default) =>
        _db.Incidencias
            .AsNoTracking()
            .OrderByDescending(i => i.Id)
            .ToListAsync(ct);

    public Task<Incidencia?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        _db.Incidencias.FirstOrDefaultAsync(i => i.Id == id, ct);

    public async Task AgregarAsync(Incidencia incidencia, CancellationToken ct = default) =>
        await _db.Incidencias.AddAsync(incidencia, ct);

    public Task EliminarAsync(Incidencia incidencia, CancellationToken ct = default)
    {
        _db.Incidencias.Remove(incidencia);
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _db;

    public UsuarioRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default) =>
        _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, ct);
}
