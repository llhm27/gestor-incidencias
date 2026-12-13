using GestorIncidencias.Application.Common;
using GestorIncidencias.Application.DTOs;
using GestorIncidencias.Application.Interfaces;
using GestorIncidencias.Domain.Entities;
using GestorIncidencias.Domain.Enums;
using GestorIncidencias.Domain.Exceptions;

namespace GestorIncidencias.Application.Services;

public interface IIncidenciaService
{
    Task<List<IncidenciaDto>> ListarAsync(CancellationToken ct = default);
    Task<Resultado<IncidenciaDto>> ObtenerAsync(int id, CancellationToken ct = default);
    Task<Resultado<IncidenciaDto>> CrearAsync(CrearIncidenciaRequest request, CancellationToken ct = default);
    Task<Resultado<IncidenciaDto>> ActualizarAsync(int id, ActualizarIncidenciaRequest request, CancellationToken ct = default);
    Task<Resultado<IncidenciaDto>> CambiarEstadoAsync(int id, CambiarEstadoRequest request, CancellationToken ct = default);
    Task<Resultado<bool>> EliminarAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Casos de uso del CRUD de incidencias.
/// </summary>
public class IncidenciaService : IIncidenciaService
{
    private readonly IIncidenciaRepository _repositorio;

    public IncidenciaService(IIncidenciaRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<IncidenciaDto>> ListarAsync(CancellationToken ct = default)
    {
        var incidencias = await _repositorio.ObtenerTodasAsync(ct);
        return incidencias.Select(IncidenciaDto.DesdeEntidad).ToList();
    }

    public async Task<Resultado<IncidenciaDto>> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var incidencia = await _repositorio.ObtenerPorIdAsync(id, ct);
        return incidencia is null
            ? NoEncontrada(id)
            : Resultado<IncidenciaDto>.Exito(IncidenciaDto.DesdeEntidad(incidencia));
    }

    public async Task<Resultado<IncidenciaDto>> CrearAsync(CrearIncidenciaRequest request, CancellationToken ct = default)
    {
        try
        {
            var incidencia = new Incidencia(request.Titulo ?? string.Empty, request.Descripcion ?? string.Empty);
            await _repositorio.AgregarAsync(incidencia, ct);
            await _repositorio.GuardarCambiosAsync(ct);
            return Resultado<IncidenciaDto>.Exito(IncidenciaDto.DesdeEntidad(incidencia));
        }
        catch (DomainException ex)
        {
            return Resultado<IncidenciaDto>.Invalido(ex.Message);
        }
    }

    public async Task<Resultado<IncidenciaDto>> ActualizarAsync(int id, ActualizarIncidenciaRequest request, CancellationToken ct = default)
    {
        var incidencia = await _repositorio.ObtenerPorIdAsync(id, ct);
        if (incidencia is null)
        {
            return NoEncontrada(id);
        }

        try
        {
            incidencia.Actualizar(
                request.Titulo ?? string.Empty,
                request.Descripcion ?? string.Empty,
                request.Estado ?? EstadoIncidencia.Abierta);
            await _repositorio.GuardarCambiosAsync(ct);
            return Resultado<IncidenciaDto>.Exito(IncidenciaDto.DesdeEntidad(incidencia));
        }
        catch (DomainException ex)
        {
            return Resultado<IncidenciaDto>.Invalido(ex.Message);
        }
    }

    public async Task<Resultado<IncidenciaDto>> CambiarEstadoAsync(int id, CambiarEstadoRequest request, CancellationToken ct = default)
    {
        var incidencia = await _repositorio.ObtenerPorIdAsync(id, ct);
        if (incidencia is null)
        {
            return NoEncontrada(id);
        }

        if (request.Estado is null)
        {
            return Resultado<IncidenciaDto>.Invalido("El estado es obligatorio (Abierta o Resuelta).");
        }

        try
        {
            incidencia.CambiarEstado(request.Estado.Value);
            await _repositorio.GuardarCambiosAsync(ct);
            return Resultado<IncidenciaDto>.Exito(IncidenciaDto.DesdeEntidad(incidencia));
        }
        catch (DomainException ex)
        {
            return Resultado<IncidenciaDto>.Invalido(ex.Message);
        }
    }

    public async Task<Resultado<bool>> EliminarAsync(int id, CancellationToken ct = default)
    {
        var incidencia = await _repositorio.ObtenerPorIdAsync(id, ct);
        if (incidencia is null)
        {
            return Resultado<bool>.NoEncontrado($"No existe la incidencia con id {id}.");
        }

        await _repositorio.EliminarAsync(incidencia, ct);
        await _repositorio.GuardarCambiosAsync(ct);
        return Resultado<bool>.Exito(true);
    }

    private static Resultado<IncidenciaDto> NoEncontrada(int id) =>
        Resultado<IncidenciaDto>.NoEncontrado($"No existe la incidencia con id {id}.");
}
