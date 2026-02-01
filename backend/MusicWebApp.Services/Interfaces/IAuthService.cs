using MusicWebApp.Services.DTOs.Requests;
using MusicWebApp.Services.DTOs.Responses;

namespace MusicWebApp.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request);
    Task RevokeTokenAsync(RefreshTokenRequest request);
}
