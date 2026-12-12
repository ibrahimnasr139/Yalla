using System.Security.Cryptography;
using System.Text;

namespace Application.Helpers
{
    public static class DocumentNumberHelper
    {
        public static string Hash(string docNumber, string secretKey)
        {
            var normalizedNumber = docNumber.Trim();
            var key = Encoding.UTF8.GetBytes(secretKey);
            var data = Encoding.UTF8.GetBytes(normalizedNumber);
            var hash = HMACSHA256.HashData(key, data);
            return Convert.ToHexString(hash);
        }
        public static string GetLast4(string docNumber) => docNumber[^4..];
    }
}