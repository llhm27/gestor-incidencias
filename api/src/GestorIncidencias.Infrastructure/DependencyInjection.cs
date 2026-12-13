using GestorIncidencias.Application.Interfaces;
using GestorIncidencias.Infrastructure.Persistence;
using GestorIncidencias.Infrastructure.Repositories;
using GestorIncidencias.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestorIncidencias.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registra la persistencia y la seguridad que implementan los contratos de Aplicación.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cadena = configuration.GetConnectionString("IncidenciasDb") ?? "Data Source=incidencias.db";

        services.AddDbContext<AppDbContext>(opciones => opciones.UseSqlite(cadena));

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.Seccion));

        services.AddScoped<IIncidenciaRepository, IncidenciaRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
