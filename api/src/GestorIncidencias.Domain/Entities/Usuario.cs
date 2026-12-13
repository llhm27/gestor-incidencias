namespace GestorIncidencias.Domain.Entities;

/// <summary>
/// Cuenta que puede iniciar sesión. La contraseña nunca se guarda en texto plano,
/// solo su hash y su sal.
/// </summary>
public class Usuario
{
    public int Id { get; private set; }
    public string NombreUsuario { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string PasswordSalt { get; private set; } = string.Empty;

    private Usuario()
    {
    }

    public Usuario(string nombreUsuario, string passwordHash, string passwordSalt)
    {
        NombreUsuario = nombreUsuario.Trim();
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
    }
}
