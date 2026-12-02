using System.Security.Cryptography;
using System.Text;

namespace PapelariaApp.Util
{
    public static class Seguranca
    {
        /// <summary>
        /// Gera o hash SHA-256 (hexadecimal minúsculo), no mesmo formato do SHA2(senha, 256) do MySQL.
        /// </summary>
        public static string Sha256(string texto)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto ?? ""));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}
