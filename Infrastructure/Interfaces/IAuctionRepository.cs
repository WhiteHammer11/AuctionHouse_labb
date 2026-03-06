using AuctionHouse_labb.Core.Entities;

namespace AuctionHouse_labb.Infrastructure.Interfaces;

public interface IAuctionRepository
{
    Task<Auction?> GetByIdAsync(int id);
    Task<Auction?> GetByIdWithBidsAsync(int id);
    Task<Auction?> GetByIdWithDetailsAsync(int id);
    Task<List<Auction>> GetActiveAuctionsAsync(string? search, bool includeClosed);
    Task AddAsync(Auction auction);
    Task SaveChangesAsync();
}