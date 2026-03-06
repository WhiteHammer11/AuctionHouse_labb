using AuctionHouse_labb.Core.Dtos.Auctions;
using AuctionHouse_labb.Core.Dtos.Bids;

namespace AuctionHouse_labb.Core.Interfaces;

public interface IAuctionService
{
    Task<object> CreateAsync(int userId, CreateAuctionDto dto);
    Task<List<object>> GetAsync(string? search, bool includeClosed);
    Task<AuctionDetailsDto> GetDetailsAsync(int id);
    Task<object> PlaceBidAsync(int auctionId, int userId, PlaceBidDto dto);
    Task UndoBidAsync(int auctionId, int bidId, int userId);
    Task UpdateAsync(int id, int userId, UpdateAuctionDto dto);
}