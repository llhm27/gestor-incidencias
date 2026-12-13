using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace GestorIncidencias.Infrastructure.Security;

/// <summary>
/// Configuración del JWT (sección "Jwt" de appsettings).
/// La clave NO se guarda en el repositorio: se configura con user-secrets o variable de entorno.
/// </summary>
public class JwtSettings
{
    public const string Seccion = "Jwt";

    public string Issuer { get; set; } = "GestorIncidencias.Api";
    public string Audience { get; set; } = "GestorIncidencias.Android";
    public string Key { get; set; } = string.Empty;
    public int MinutosExpiracion { get; set; } = 60;

    /// <summary>
    /// Clave simétrica para firmar (HS256). Debe tener al menos 32 bytes.
    /// </summary>
    public SymmetricSecurityKey ObtenerClaveFirma()
    {
        var bytes = Encoding.UTF8.GetBytes(Key);
        if (bytes.Length < 32)
        {
            throw new InvalidOperationException(
                "La clave Jwt:Key debe tener al menos 32 caracteres. Configúrala con user-secrets o la variable de entorno Jwt__Key.");
        }

        return new SymmetricSecurityKey(bytes);
    }
}
