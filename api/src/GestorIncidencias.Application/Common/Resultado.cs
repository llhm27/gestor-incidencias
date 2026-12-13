namespace GestorIncidencias.Application.Common;

/// <summary>
/// Tipo de resultado de un caso de uso. La capa de Presentación lo traduce
/// a un código HTTP; la capa de Aplicación no conoce HTTP.
/// </summary>
public enum TipoResultado
{
    Exito,
    Invalido,
    NoEncontrado,
    NoAutorizado
}

/// <summary>
/// Resultado de un caso de uso: el valor cuando sale bien o el error cuando no.
/// </summary>
public class Resultado<T>
{
    public TipoResultado Tipo { get; }
    public T? Valor { get; }
    public string? Error { get; }

    public bool EsExito => Tipo == TipoResultado.Exito;

    private Resultado(TipoResultado tipo, T? valor, string? error)
    {
        Tipo = tipo;
        Valor = valor;
        Error = error;
    }

    public static Resultado<T> Exito(T valor) => new(TipoResultado.Exito, valor, null);
    public static Resultado<T> Invalido(string error) => new(TipoResultado.Invalido, default, error);
    public static Resultado<T> NoEncontrado(string error) => new(TipoResultado.NoEncontrado, default, error);
    public static Resultado<T> NoAutorizado(string error) => new(TipoResultado.NoAutorizado, default, error);
}
