using AuctionHouse_labb.Auth;
using AuctionHouse_labb.Core.Dtos.Auth;
using AuctionHouse_labb.Core.Entities;
using AuctionHouse_labb.Core.Interfaces;
using AuctionHouse_labb.Infrastructure.Interfaces;

namespace AuctionHouse_labb.Core.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly JwtTokenService _jwt;

    public AuthService(IUserRepository users, JwtTokenService jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest req)
    {
        var email = req.Email.Trim().ToLower();

        var exists = await _users.EmailExistsAsync(email);
        if (exists) throw new InvalidOperationException("Email already exists.");

        var user = new User
        {
            Name = req.Name.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role = "User",
            IsActive = true
        };

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        var token = _jwt.CreateToken(user);
        return new AuthResponse(token, user.Id, user.Name, user.Role);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest req)
    {
        var email = req.Email.Trim().ToLower();

        var user = await _users.GetByEmailAsync(email);
        if (user is null) throw new UnauthorizedAccessException("Invalid credentials.");

        if (!user.IsActive) throw new UnauthorizedAccessException("Account is disabled.");

        var ok = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);
        if (!ok) throw new UnauthorizedAccessException("Invalid credentials.");

        var token = _jwt.CreateToken(user);
        return new AuthResponse(token, user.Id, user.Name, user.Role);
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest req)
    {
        var user = await _users.GetByIdAsync(userId);
        if (user is null) throw new UnauthorizedAccessException();

        var ok = BCrypt.Net.BCrypt.Verify(req.CurrentPassword, user.PasswordHash);
        if (!ok) throw new InvalidOperationException("Current password is wrong.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        await _users.SaveChangesAsync();
    }
}