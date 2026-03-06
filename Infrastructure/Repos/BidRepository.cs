using AuctionHouse_labb.Core.Entities;
using AuctionHouse_labb.Infrastructure.Data;
using AuctionHouse_labb.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuctionHouse_labb.Infrastructure.Repos;

public class BidRepository : IBidRepository
{
    private readonly AppDbContext _db;

    public BidRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Bid?> GetByIdAsync(int bidId, int auctionId)
        => _db.Bids.FirstOrDefaultAsync(b => b.Id == bidId && b.AuctionId == auctionId);

    public async Task AddAsync(Bid bid)
    {
        _db.Bids.Add(bid);
        await Task.CompletedTask;
    }

    public async Task RemoveAsync(Bid bid)
    {
        _db.Bids.Remove(bid);
        await Task.CompletedTask;
    }

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}