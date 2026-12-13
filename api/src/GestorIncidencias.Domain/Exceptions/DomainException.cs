namespace GestorIncidencias.Domain.Exceptions;

/// <summary>
/// Se lanza cuando se intenta romper una regla del dominio
/// (por ejemplo, crear una incidencia sin título).
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
