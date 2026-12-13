using GestorIncidencias.Application.Interfaces;
using GestorIncidencias.Domain.Entities;
using GestorIncidencias.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GestorIncidencias.Infrastructure.Persistence;

/// <summary>
/// Crea la base de datos si no existe, la cuenta de prueba y algunas incidencias ficticias.
/// </summary>
public static class DataSeeder
{
    // Contraseña ficticia de respaldo, solo para pruebas locales (no es una contraseña real).
    private const string PasswordPruebaPorDefecto = "Demo123*";

    public static async Task InicializarAsync(IServiceProvider servicios)
    {
        using var scope = servicios.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");

        await db.Database.EnsureCreatedAsync();

        // Cuenta de prueba: se toma de la configuración (CuentaPrueba:Usuario / CuentaPrueba:Password).
        var nombreUsuario = config["CuentaPrueba:Usuario"];
        if (string.IsNullOrWhiteSpace(nombreUsuario))
        {
            nombreUsuario = "demo";
        }

        var password = config["CuentaPrueba:Password"];
        if (string.IsNullOrWhiteSpace(password))
        {
            password = PasswordPruebaPorDefecto;
            logger.LogWarning(
                "CuentaPrueba:Password no está configurada. Se usa la contraseña ficticia por defecto ({Password}).",
                PasswordPruebaPorDefecto);
        }

        if (!await db.Usuarios.AnyAsync(u => u.NombreUsuario == nombreUsuario))
        {
            var (hash, salt) = hasher.Hashear(password);
            db.Usuarios.Add(new Usuario(nombreUsuario, hash, salt));
            logger.LogInformation("Cuenta de prueba creada: {Usuario}", nombreUsuario);
        }

        // Incidencias ficticias de ejemplo, solo si la tabla está vacía.
        if (!await db.Incidencias.AnyAsync())
        {
            var impresora = new Incidencia("Impresora sin conexión", "La impresora del segundo piso no aparece en la red.");
            var correo = new Incidencia("Correo no sincroniza", "El correo del área de ventas no recibe mensajes desde ayer.");
            var wifi = new Incidencia("Wi-Fi lento en sala de reuniones", "La velocidad baja mucho cuando hay más de 5 personas conectadas.");
            wifi.CambiarEstado(EstadoIncidencia.Resuelta);

            db.Incidencias.AddRange(impresora, correo, wifi);
        }

        await db.SaveChangesAsync();
    }
}
