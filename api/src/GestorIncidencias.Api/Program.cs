using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using GestorIncidencias.Api;
using GestorIncidencias.Application.Services;
using GestorIncidencias.Infrastructure;
using GestorIncidencias.Infrastructure.Persistence;
using GestorIncidencias.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Clave JWT: nunca se sube al repositorio.
// Se configura con user-secrets o con la variable de entorno Jwt__Key.
// Si no existe, se genera una clave aleatoria temporal (los tokens dejan de
// servir al reiniciar la API, lo cual es aceptable para pruebas locales).
// ---------------------------------------------------------------------------
if (string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Key"]))
{
    builder.Configuration["Jwt:Key"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    Console.WriteLine("AVISO: Jwt:Key no está configurada. Se generó una clave temporal para esta ejecución.");
}

var jwtSettings = builder.Configuration.GetSection(JwtSettings.Seccion).Get<JwtSettings>() ?? new JwtSettings();

// Capas internas
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IIncidenciaService, IncidenciaService>();

// Controladores + JSON con estados como texto ("Abierta" / "Resuelta")
builder.Services
    .AddControllers()
    .AddJsonOptions(opciones =>
    {
        opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    })
    .ConfigureApiBehaviorOptions(opciones =>
    {
        // Respuesta 400 uniforme cuando la validación falla (por ejemplo, título vacío).
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            var errores = contexto.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(
                    e => string.IsNullOrEmpty(e.Key) ? "solicitud" : JsonNamingPolicy.CamelCase.ConvertName(e.Key.TrimStart('$', '.')),
                    e => e.Value!.Errors.Select(err =>
                        string.IsNullOrWhiteSpace(err.ErrorMessage) ? "Valor no válido." : err.ErrorMessage).ToArray());

            return new BadRequestObjectResult(new RespuestaError("Datos no válidos.", errores));
        };
    });

// Autenticación JWT Bearer
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = false;
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = jwtSettings.ObtenerClaveFirma(),
            ValidateLifetime = true,
            // Sin tolerancia: el token vence exactamente a la hora indicada.
            ClockSkew = TimeSpan.Zero
        };

        // Respuesta 401 en JSON, indicando si el token falta, es inválido o expiró.
        opciones.Events = new JwtBearerEvents
        {
            OnChallenge = async contexto =>
            {
                contexto.HandleResponse();

                var mensaje = contexto.AuthenticateFailure switch
                {
                    SecurityTokenExpiredException => "La sesión expiró. Inicia sesión de nuevo.",
                    not null => "Token inválido. Inicia sesión de nuevo.",
                    null => "Falta el token de acceso (Authorization: Bearer <token>)."
                };

                contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
                contexto.Response.Headers.WWWAuthenticate = "Bearer";
                await contexto.Response.WriteAsJsonAsync(new RespuestaError(mensaje));
            }
        };
    });

builder.Services.AddAuthorization();

// Swagger para probar la API desde el navegador, con soporte para el token Bearer
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.SwaggerDoc("v1", new OpenApiInfo { Title = "Gestor de Incidencias API", Version = "v1" });
    opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Pega solo el token (sin la palabra Bearer)."
    });
    opciones.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Errores no controlados: 500 en JSON, sin detalles internos.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async contexto =>
    {
        var error = contexto.Features.Get<IExceptionHandlerFeature>()?.Error;
        app.Logger.LogError(error, "Error no controlado");
        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await contexto.Response.WriteAsJsonAsync(new RespuestaError("Ocurrió un error interno en el servidor."));
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Nota: no se usa UseHttpsRedirection para que el emulador Android pueda usar HTTP local.
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Crea la base SQLite, la cuenta de prueba y datos ficticios.
await DataSeeder.InicializarAsync(app.Services);

app.Run();

// Necesario para las pruebas de integración (WebApplicationFactory<Program>).
public partial class Program
{
}
