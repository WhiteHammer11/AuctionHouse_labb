using AuctionHouse_labb.Core.Entities;
using AuctionHouse_labb.Infrastructure.Data;
using AuctionHouse_labb.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuctionHouse_labb.Infrastructure.Repos;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<bool> EmailExistsAsync(string email)
        => _db.Users.AsNoTracking().AnyAsync(u => u.Email == email);

    public Task<User?> GetByEmailAsync(string email)
        => _db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public Task<User?> GetByIdAsync(int id)
        => _db.Users.FindAsync(id).AsTask();

    public async Task AddAsync(User user)
    {
        _db.Users.Add(user);
        await Task.CompletedTask;
    }

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}