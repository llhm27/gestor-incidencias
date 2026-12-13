using System.Security.Cryptography;
using GestorIncidencias.Application.Interfaces;

namespace GestorIncidencias.Infrastructure.Security;

/// <summary>
/// Hash de contraseñas con PBKDF2 (SHA-256, 100 000 iteraciones y sal aleatoria).
/// La contraseña nunca se guarda en texto plano.
/// </summary>
public class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const int TamanoSal = 16;
    private const int TamanoHash = 32;
    private const int Iteraciones = 100_000;

    public (string Hash, string Salt) Hashear(string password)
    {
        var sal = RandomNumberGenerator.GetBytes(TamanoSal);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, sal, Iteraciones, HashAlgorithmName.SHA256, TamanoHash);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(sal));
    }

    public bool Verificar(string password, string hash, string salt)
    {
        var sal = Convert.FromBase64String(salt);
        var esperado = Convert.FromBase64String(hash);
        var calculado = Rfc2898DeriveBytes.Pbkdf2(password, sal, Iteraciones, HashAlgorithmName.SHA256, TamanoHash);
        // Comparación en tiempo constante para no filtrar información por el tiempo de respuesta.
        return CryptographicOperations.FixedTimeEquals(calculado, esperado);
    }
}
