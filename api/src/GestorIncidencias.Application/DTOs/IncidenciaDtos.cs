using System.ComponentModel.DataAnnotations;
using GestorIncidencias.Domain.Entities;
using GestorIncidencias.Domain.Enums;

namespace GestorIncidencias.Application.DTOs;

/// <summary>
/// Incidencia tal como la devuelve la API.
/// </summary>
public class IncidenciaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public EstadoIncidencia Estado { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }

    public static IncidenciaDto DesdeEntidad(Incidencia incidencia) => new()
    {
        Id = incidencia.Id,
        Titulo = incidencia.Titulo,
        Descripcion = incidencia.Descripcion,
        Estado = incidencia.Estado,
        FechaCreacion = incidencia.FechaCreacion,
        FechaActualizacion = incidencia.FechaActualizacion
    };
}

/// <summary>
/// Datos para crear una incidencia. Toda incidencia nueva empieza Abierta.
/// </summary>
public class CrearIncidenciaRequest
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(Incidencia.TituloMaximo, ErrorMessage = "El título no puede tener más de 100 caracteres.")]
    public string? Titulo { get; set; }

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(Incidencia.DescripcionMaxima, ErrorMessage = "La descripción no puede tener más de 1000 caracteres.")]
    public string? Descripcion { get; set; }
}

/// <summary>
/// Datos para editar una incidencia completa.
/// </summary>
public class ActualizarIncidenciaRequest
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(Incidencia.TituloMaximo, ErrorMessage = "El título no puede tener más de 100 caracteres.")]
    public string? Titulo { get; set; }

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(Incidencia.DescripcionMaxima, ErrorMessage = "La descripción no puede tener más de 1000 caracteres.")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio (Abierta o Resuelta).")]
    public EstadoIncidencia? Estado { get; set; }
}

/// <summary>
/// Datos para cambiar solo el estado.
/// </summary>
public class CambiarEstadoRequest
{
    [Required(ErrorMessage = "El estado es obligatorio (Abierta o Resuelta).")]
    public EstadoIncidencia? Estado { get; set; }
}
