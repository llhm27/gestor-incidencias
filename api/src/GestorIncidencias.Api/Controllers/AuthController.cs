using GestorIncidencias.Application.Common;
using GestorIncidencias.Application.DTOs;
using GestorIncidencias.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestorIncidencias.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Inicia sesión y devuelve un JWT con fecha de expiración.
    /// </summary>
    /// <response code="200">Credenciales correctas: devuelve el token.</response>
    /// <response code="400">Falta el usuario o la contraseña.</response>
    /// <response code="401">Usuario o contraseña incorrectos.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var resultado = await _authService.LoginAsync(request, ct);

        return resultado.Tipo switch
        {
            TipoResultado.Exito => Ok(resultado.Valor),
            TipoResultado.NoAutorizado => Unauthorized(new RespuestaError(resultado.Error!)),
            _ => BadRequest(new RespuestaError(resultado.Error!))
        };
    }
}
