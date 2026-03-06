using AuctionHouse_labb.Core.Entities;
using AuctionHouse_labb.Infrastructure.Data;
using AuctionHouse_labb.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuctionHouse_labb.Infrastructure.Repos;

public class AuctionRepository : IAuctionRepository
{
    private readonly AppDbContext _db;

    public AuctionRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Auction?> GetByIdAsync(int id)
        => _db.Auctions.FirstOrDefaultAsync(a => a.Id == id);

    public Task<Auction?> GetByIdWithBidsAsync(int id)
        => _db.Auctions
            .Include(a => a.Bids)
            .FirstOrDefaultAsync(a => a.Id == id);

    public Task<Auction?> GetByIdWithDetailsAsync(int id)
        => _db.Auctions
            .Include(a => a.CreatedByUser)
            .Include(a => a.Bids)
                .ThenInclude(b => b.User)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<List<Auction>> GetActiveAuctionsAsync(string? search, bool includeClosed)
    {
        var now = DateTime.UtcNow;

        var query = _db.Auctions.AsNoTracking().Where(a => a.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a => a.Title.Contains(search));

        if (!includeClosed)
            query = query.Where(a => a.EndAt > now);

        return await query.OrderBy(a => a.EndAt).ToListAsync();
    }

    public async Task AddAsync(Auction auction)
    {
        _db.Auctions.Add(auction);
        await Task.CompletedTask;
    }

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}