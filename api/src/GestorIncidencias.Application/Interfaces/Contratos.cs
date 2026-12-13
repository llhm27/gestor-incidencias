using GestorIncidencias.Application.DTOs;
using GestorIncidencias.Domain.Entities;

namespace GestorIncidencias.Application.Interfaces;

// Contratos que la capa de Infraestructura implementa.
// La Aplicación solo conoce estas interfaces, no la base de datos ni la librería JWT.

public interface IIncidenciaRepository
{
    Task<List<Incidencia>> ObtenerTodasAsync(CancellationToken ct = default);
    Task<Incidencia?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task AgregarAsync(Incidencia incidencia, CancellationToken ct = default);
    Task EliminarAsync(Incidencia incidencia, CancellationToken ct = default);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default);
}

public interface IPasswordHasher
{
    (string Hash, string Salt) Hashear(string password);
    bool Verificar(string password, string hash, string salt);
}

public interface ITokenService
{
    TokenGenerado GenerarToken(Usuario usuario);
}
