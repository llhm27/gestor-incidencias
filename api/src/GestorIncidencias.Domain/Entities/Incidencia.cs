using GestorIncidencias.Domain.Enums;
using GestorIncidencias.Domain.Exceptions;

namespace GestorIncidencias.Domain.Entities;

/// <summary>
/// Entidad principal del sistema. Protege sus propias reglas:
/// título y descripción obligatorios y estado válido.
/// </summary>
public class Incidencia
{
    public const int TituloMaximo = 100;
    public const int DescripcionMaxima = 1000;

    public int Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public EstadoIncidencia Estado { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaActualizacion { get; private set; }

    // Constructor vacío requerido por Entity Framework Core.
    private Incidencia()
    {
    }

    public Incidencia(string titulo, string descripcion)
    {
        EstablecerDatos(titulo, descripcion);
        Estado = EstadoIncidencia.Abierta;
        FechaCreacion = DateTime.UtcNow;
        FechaActualizacion = FechaCreacion;
    }

    public void Actualizar(string titulo, string descripcion, EstadoIncidencia estado)
    {
        EstablecerDatos(titulo, descripcion);
        CambiarEstado(estado);
    }

    public void CambiarEstado(EstadoIncidencia estado)
    {
        if (!Enum.IsDefined(typeof(EstadoIncidencia), estado))
        {
            throw new DomainException("El estado debe ser Abierta o Resuelta.");
        }

        Estado = estado;
        FechaActualizacion = DateTime.UtcNow;
    }

    private void EstablecerDatos(string titulo, string descripcion)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new DomainException("El título es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(descripcion))
        {
            throw new DomainException("La descripción es obligatoria.");
        }

        titulo = titulo.Trim();
        descripcion = descripcion.Trim();

        if (titulo.Length > TituloMaximo)
        {
            throw new DomainException($"El título no puede tener más de {TituloMaximo} caracteres.");
        }

        if (descripcion.Length > DescripcionMaxima)
        {
            throw new DomainException($"La descripción no puede tener más de {DescripcionMaxima} caracteres.");
        }

        Titulo = titulo;
        Descripcion = descripcion;
        FechaActualizacion = DateTime.UtcNow;
    }
}
