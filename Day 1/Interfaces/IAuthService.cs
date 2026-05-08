using Day_1.Model;
using System.Security.Claims;

namespace Day_1.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> CreateAccessTokenAsync(AppUser user);
        Task<AuthResponse?> RefreshTokenAsync(string refreshToken);
        Task<bool> RevokeRefreshTokenAsync(string refreshToken);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
    public record AuthResponse(string token, string refreshToken, DateTime tokenExpiresIn, DateTime refreshTokenExpiresIn);

}
