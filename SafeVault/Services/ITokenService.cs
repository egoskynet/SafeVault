using SafeVault.Models;

namespace SafeVault.Services
{
    public interface ITokenService
    {
        Task<(string accessToken, string refreshToken)> CreateTokensAsync(ApplicationUser user, string ipAddress);
        Task<(string accessToken, string refreshToken)?> RefreshTokensAsync(string refreshToken, string ipAddress);
    }
}
