using System.Security.Cryptography;

namespace ResignationAPI.Services.Security
{
    public class TokenService : ITokenService
    {
        public string GenerateToken(int bytes = 32)
        {
            var data = RandomNumberGenerator.GetBytes(bytes);
            return Convert.ToBase64String(data)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }
    }
}
