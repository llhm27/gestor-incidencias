using GestorIncidencias.Application.Common;
using GestorIncidencias.Application.DTOs;
using GestorIncidencias.Application.Interfaces;

namespace GestorIncidencias.Application.Services;

public interface IAuthService
{
    Task<Resultado<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
}

/// <summary>
/// Caso de uso: iniciar sesión. Valida las credenciales y pide un token.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;

    public AuthService(IUsuarioRepository usuarios, IPasswordHasher hasher, ITokenService tokens)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _tokens = tokens;
    }

    public async Task<Resultado<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Usuario) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Resultado<LoginResponse>.Invalido("El usuario y la contraseña son obligatorios.");
        }

        var usuario = await _usuarios.ObtenerPorNombreAsync(request.Usuario.Trim(), ct);

        // Mismo mensaje si el usuario no existe o si la contraseña es incorrecta,
        // para no revelar qué cuentas existen.
        if (usuario is null || !_hasher.Verificar(request.Password, usuario.PasswordHash, usuario.PasswordSalt))
        {
            return Resultado<LoginResponse>.NoAutorizado("Usuario o contraseña incorrectos.");
        }

        var token = _tokens.GenerarToken(usuario);

        return Resultado<LoginResponse>.Exito(new LoginResponse
        {
            Token = token.Token,
            ExpiraEn = token.ExpiraEn,
            Usuario = usuario.NombreUsuario
        });
    }
}
