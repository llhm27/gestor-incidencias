namespace GestorIncidencias.Api;

/// <summary>
/// Formato JSON de todos los errores de la API:
/// { "mensaje": "...", "errores": { "titulo": ["..."] } }
/// </summary>
public record RespuestaError(string Mensaje, Dictionary<string, string[]>? Errores = null);
