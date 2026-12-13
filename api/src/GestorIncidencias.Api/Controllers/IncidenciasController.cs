using GestorIncidencias.Application.Common;
using GestorIncidencias.Application.DTOs;
using GestorIncidencias.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestorIncidencias.Api.Controllers;

/// <summary>
/// CRUD de incidencias. Todos los endpoints exigen un JWT válido (Authorization: Bearer).
/// Sin token o con token vencido responden 401.
/// </summary>
[ApiController]
[Route("api/incidencias")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(typeof(RespuestaError), StatusCodes.Status401Unauthorized)]
public class IncidenciasController : ControllerBase
{
    private readonly IIncidenciaService _servicio;

    public IncidenciasController(IIncidenciaService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>Lista todas las incidencias (las más nuevas primero).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<IncidenciaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<IncidenciaDto>>> Listar(CancellationToken ct) =>
        Ok(await _servicio.ListarAsync(ct));

    /// <summary>Obtiene una incidencia por su id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct) =>
        ARespuesta(await _servicio.ObtenerAsync(id, ct));

    /// <summary>Crea una incidencia nueva (siempre empieza Abierta).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Crear([FromBody] CrearIncidenciaRequest request, CancellationToken ct)
    {
        var resultado = await _servicio.CrearAsync(request, ct);
        if (!resultado.EsExito)
        {
            return ARespuesta(resultado);
        }

        return CreatedAtAction(nameof(Obtener), new { id = resultado.Valor!.Id }, resultado.Valor);
    }

    /// <summary>Edita título, descripción y estado de una incidencia.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarIncidenciaRequest request, CancellationToken ct) =>
        ARespuesta(await _servicio.ActualizarAsync(id, request, ct));

    /// <summary>Cambia solo el estado (Abierta o Resuelta).</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoRequest request, CancellationToken ct) =>
        ARespuesta(await _servicio.CambiarEstadoAsync(id, request, ct));

    /// <summary>Elimina una incidencia.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        var resultado = await _servicio.EliminarAsync(id, ct);
        return resultado.EsExito ? NoContent() : ARespuesta(resultado);
    }

    /// <summary>
    /// Traduce el resultado del caso de uso al código HTTP correspondiente.
    /// </summary>
    private IActionResult ARespuesta<T>(Resultado<T> resultado) => resultado.Tipo switch
    {
        TipoResultado.Exito => Ok(resultado.Valor),
        TipoResultado.NoEncontrado => NotFound(new RespuestaError(resultado.Error!)),
        TipoResultado.NoAutorizado => Unauthorized(new RespuestaError(resultado.Error!)),
        _ => BadRequest(new RespuestaError(resultado.Error!))
    };
}
