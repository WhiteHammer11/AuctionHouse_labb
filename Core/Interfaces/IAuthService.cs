using AuctionHouse_labb.Core.Dtos.Auth;

namespace AuctionHouse_labb.Core.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest req);
    Task<AuthResponse> LoginAsync(LoginRequest req);
    Task ChangePasswordAsync(int userId, ChangePasswordRequest req);
}