using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GestorIncidencias.Tests;

/// <summary>
/// Levanta la API en memoria con una base SQLite temporal para cada ejecución.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _rutaDb = Path.Combine(Path.GetTempPath(), $"incidencias-test-{Guid.NewGuid():N}.db");

    public ApiFactory()
    {
        // Se configura por variables de entorno porque Program.cs lee la configuración al arrancar.
        Environment.SetEnvironmentVariable("ConnectionStrings__IncidenciasDb", $"Data Source={_rutaDb}");
        Environment.SetEnvironmentVariable("CuentaPrueba__Usuario", "demo");
        Environment.SetEnvironmentVariable("CuentaPrueba__Password", "Demo123*");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        try
        {
            File.Delete(_rutaDb);
        }
        catch (IOException)
        {
            // Si el archivo sigue en uso, se deja en la carpeta temporal.
        }
    }
}

public class ApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _cliente;

    public ApiTests(ApiFactory factory)
    {
        _cliente = factory.CreateClient();
    }

    private async Task<string> ObtenerTokenAsync()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/auth/login", new { usuario = "demo", password = "Demo123*" });
        respuesta.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("token").GetString()!;
    }

    private async Task<HttpClient> ClienteAutenticadoAsync()
    {
        var token = await ObtenerTokenAsync();
        _cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return _cliente;
    }

    [Fact]
    public async Task Listar_sin_token_devuelve_401()
    {
        var solicitud = new HttpRequestMessage(HttpMethod.Get, "/api/incidencias");
        var respuesta = await _cliente.SendAsync(solicitud);
        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact]
    public async Task Token_invalido_devuelve_401()
    {
        var solicitud = new HttpRequestMessage(HttpMethod.Get, "/api/incidencias");
        solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "token.falso.123");
        var respuesta = await _cliente.SendAsync(solicitud);
        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact]
    public async Task Login_con_contrasena_incorrecta_devuelve_401()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/auth/login", new { usuario = "demo", password = "mala" });
        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact]
    public async Task Login_sin_datos_devuelve_400()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/auth/login", new { usuario = "", password = "" });
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Login_correcto_devuelve_token_con_expiracion()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/auth/login", new { usuario = "demo", password = "Demo123*" });
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("token").GetString()));
        Assert.True(json.RootElement.GetProperty("expiraEn").GetDateTime() > DateTime.UtcNow);
    }

    [Fact]
    public async Task Crear_sin_titulo_devuelve_400()
    {
        var cliente = await ClienteAutenticadoAsync();
        var respuesta = await cliente.PostAsJsonAsync("/api/incidencias", new { titulo = " ", descripcion = "Algo" });
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Obtener_inexistente_devuelve_404()
    {
        var cliente = await ClienteAutenticadoAsync();
        var respuesta = await cliente.GetAsync("/api/incidencias/999999");
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task Flujo_crud_completo()
    {
        var cliente = await ClienteAutenticadoAsync();

        // Crear -> 201
        var crear = await cliente.PostAsJsonAsync("/api/incidencias",
            new { titulo = "Prueba", descripcion = "Incidencia de prueba" });
        Assert.Equal(HttpStatusCode.Created, crear.StatusCode);
        using var creada = JsonDocument.Parse(await crear.Content.ReadAsStringAsync());
        var id = creada.RootElement.GetProperty("id").GetInt32();
        Assert.Equal("Abierta", creada.RootElement.GetProperty("estado").GetString());

        // Listar -> 200
        var listar = await cliente.GetAsync("/api/incidencias");
        Assert.Equal(HttpStatusCode.OK, listar.StatusCode);

        // Editar -> 200
        var editar = await cliente.PutAsJsonAsync($"/api/incidencias/{id}",
            new { titulo = "Prueba editada", descripcion = "Descripción editada", estado = "Abierta" });
        Assert.Equal(HttpStatusCode.OK, editar.StatusCode);

        // Cambiar estado -> 200
        var estado = await cliente.PatchAsJsonAsync($"/api/incidencias/{id}/estado", new { estado = "Resuelta" });
        Assert.Equal(HttpStatusCode.OK, estado.StatusCode);
        using var conEstado = JsonDocument.Parse(await estado.Content.ReadAsStringAsync());
        Assert.Equal("Resuelta", conEstado.RootElement.GetProperty("estado").GetString());

        // Estado inválido -> 400
        var estadoMalo = await cliente.PatchAsJsonAsync($"/api/incidencias/{id}/estado", new { estado = "Cerrada" });
        Assert.Equal(HttpStatusCode.BadRequest, estadoMalo.StatusCode);

        // Eliminar -> 204 y luego 404
        var eliminar = await cliente.DeleteAsync($"/api/incidencias/{id}");
        Assert.Equal(HttpStatusCode.NoContent, eliminar.StatusCode);

        var obtener = await cliente.GetAsync($"/api/incidencias/{id}");
        Assert.Equal(HttpStatusCode.NotFound, obtener.StatusCode);
    }
}
