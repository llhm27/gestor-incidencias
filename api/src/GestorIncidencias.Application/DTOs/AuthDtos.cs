using System.ComponentModel.DataAnnotations;

namespace GestorIncidencias.Application.DTOs;

/// <summary>
/// Datos que envía la app para iniciar sesión.
/// </summary>
public class LoginRequest
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    public string? Usuario { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string? Password { get; set; }
}

/// <summary>
/// Respuesta del login: el token JWT y cuándo vence.
/// </summary>
public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string TipoToken { get; set; } = "Bearer";
    public DateTime ExpiraEn { get; set; }
    public string Usuario { get; set; } = string.Empty;
}

/// <summary>
/// Token generado por la infraestructura.
/// </summary>
public record TokenGenerado(string Token, DateTime ExpiraEn);
