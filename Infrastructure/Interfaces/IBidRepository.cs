using AuctionHouse_labb.Core.Entities;

namespace AuctionHouse_labb.Infrastructure.Interfaces;

public interface IBidRepository
{
    Task<Bid?> GetByIdAsync(int bidId, int auctionId);
    Task AddAsync(Bid bid);
    Task RemoveAsync(Bid bid);
    Task SaveChangesAsync();
}