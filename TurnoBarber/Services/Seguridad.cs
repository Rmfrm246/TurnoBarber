using System.Security.Cryptography;
using System.Text;

namespace TurnoBarber.Services;

// Aquí pusimos lo de convertir la clave en hash pa usarlo en dos lados:
// en el AuthService cuando alguien se registra o entra
// y en BaseDatos cuando se crea la cuenta del barbero la primera vez
public static class Seguridad
{
    // Convierte la clave en un hash SHA256, sale un chorro de letras y números
    // Así nadie puede saber la clave original aunque abra la base de datos
    public static string HashearLaClave(string clave)
    {
        byte[] losBytes = SHA256.HashData(Encoding.UTF8.GetBytes(clave));
        return Convert.ToHexString(losBytes);
    }
}
