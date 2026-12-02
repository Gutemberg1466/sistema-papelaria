using System.Security.Cryptography;
using System.Text;

namespace PapelariaApp.Util;

/// <summary>Hash de senha: SHA-256 hexadecimal minúsculo de (salt + senha), igual ao SHA2() do script SQL.</summary>
public static class Seguranca
{
    public static string GerarSalt() => Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();

    public static string Hash(string salt, string senha)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + senha));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
