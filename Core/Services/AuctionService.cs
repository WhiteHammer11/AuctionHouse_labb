using AuctionHouse_labb.Core.Dtos.Auctions;
using AuctionHouse_labb.Core.Dtos.Bids;
using AuctionHouse_labb.Core.Entities;
using AuctionHouse_labb.Core.Interfaces;
using AuctionHouse_labb.Infrastructure.Interfaces;

namespace AuctionHouse_labb.Core.Services;

public class AuctionService : IAuctionService
{
    private readonly IAuctionRepository _auctions;
    private readonly IBidRepository _bids;

    public AuctionService(IAuctionRepository auctions, IBidRepository bids)
    {
        _auctions = auctions;
        _bids = bids;
    }

    public async Task<object> CreateAsync(int userId, CreateAuctionDto dto)
    {
        var auction = new Auction
        {
            Title = dto.Title,
            Description = dto.Description,
            StartingPrice = dto.StartingPrice,
            StartAt = DateTime.UtcNow,
            EndAt = dto.EndAt,
            CreatedByUserId = userId,
            IsActive = true
        };

        await _auctions.AddAsync(auction);
        await _auctions.SaveChangesAsync();

        // Matchar tidigare response
        return new
        {
            id = auction.Id,
            title = auction.Title,
            description = auction.Description,
            startingPrice = auction.StartingPrice,
            startAt = auction.StartAt,
            endAt = auction.EndAt,
            isActive = auction.IsActive,
            createdByUserId = auction.CreatedByUserId
        };
    }

    public async Task<List<object>> GetAsync(string? search, bool includeClosed)
    {
        var list = await _auctions.GetActiveAuctionsAsync(search, includeClosed);

        return list.Select(a => (object)new
        {
            id = a.Id,
            title = a.Title,
            description = a.Description,
            startingPrice = a.StartingPrice,
            startAt = a.StartAt,
            endAt = a.EndAt,
            isActive = a.IsActive
        }).ToList();
    }

    public async Task<AuctionDetailsDto> GetDetailsAsync(int id)
    {
        var auction = await _auctions.GetByIdWithDetailsAsync(id);
        if (auction is null) throw new KeyNotFoundException("Auction not found.");

        var now = DateTime.UtcNow;
        var isOpen = auction.IsActive && auction.EndAt > now;

        var highest = auction.Bids
            .OrderByDescending(b => b.Amount)
            .ThenByDescending(b => b.CreatedAt)
            .FirstOrDefault();

        var dto = new AuctionDetailsDto
        {
            Id = auction.Id,
            Title = auction.Title,
            Description = auction.Description,
            StartingPrice = auction.StartingPrice,
            StartAt = auction.StartAt,
            EndAt = auction.EndAt,
            IsActive = auction.IsActive,
            IsOpen = isOpen,
            CreatedByUserId = auction.CreatedByUserId,
            CreatedByName = auction.CreatedByUser.Name,
            HighestBid = highest?.Amount,
            WinningBid = highest is null ? null : new BidDto
            {
                Id = highest.Id,
                UserId = highest.UserId,
                UserName = highest.User.Name,
                Amount = highest.Amount,
                CreatedAt = highest.CreatedAt
            }
        };

        if (isOpen)
        {
            dto.Bids = auction.Bids
                .OrderByDescending(b => b.CreatedAt)
                .Select(b => new BidDto
                {
                    Id = b.Id,
                    UserId = b.UserId,
                    UserName = b.User.Name,
                    Amount = b.Amount,
                    CreatedAt = b.CreatedAt
                })
                .ToList();
        }

        return dto;
    }

    public async Task<object> PlaceBidAsync(int auctionId, int userId, PlaceBidDto dto)
    {
        var auction = await _auctions.GetByIdWithBidsAsync(auctionId);
        if (auction is null) throw new KeyNotFoundException("Auction not found");

        var now = DateTime.UtcNow;
        if (!auction.IsActive) throw new InvalidOperationException("Auction is inactive");
        if (auction.EndAt <= now) throw new InvalidOperationException("Auction is closed");
        if (auction.CreatedByUserId == userId) throw new UnauthorizedAccessException("You cannot bid on your own auction.");

        var currentMax = auction.Bids.Count == 0
            ? auction.StartingPrice
            : auction.Bids.Max(b => b.Amount);

        if (dto.Amount <= currentMax)
            throw new InvalidOperationException($"Bid too low. Current highest bid is {currentMax}");

        var bid = new Bid
        {
            AuctionId = auction.Id,
            UserId = userId,
            Amount = dto.Amount,
            CreatedAt = DateTime.UtcNow
        };

        await _bids.AddAsync(bid);
        await _bids.SaveChangesAsync();

        return new { bid.Id, bid.Amount, bid.CreatedAt };
    }

    public async Task UndoBidAsync(int auctionId, int bidId, int userId)
    {
        var auction = await _auctions.GetByIdWithBidsAsync(auctionId);
        if (auction is null) throw new KeyNotFoundException("Auction not found.");

        var now = DateTime.UtcNow;
        if (!auction.IsActive) throw new InvalidOperationException("Auction is inactive.");
        if (auction.EndAt <= now) throw new InvalidOperationException("Auction is closed.");

        var bid = await _bids.GetByIdAsync(bidId, auctionId);
        if (bid is null) throw new KeyNotFoundException("Bid not found.");

        if (bid.UserId != userId) throw new UnauthorizedAccessException("You can only undo your own bid.");

        var latestBidId = auction.Bids
            .OrderByDescending(b => b.CreatedAt)
            .ThenByDescending(b => b.Id)
            .Select(b => b.Id)
            .FirstOrDefault();

        if (bid.Id != latestBidId)
            throw new InvalidOperationException("Only the latest bid can be undone.");

        await _bids.RemoveAsync(bid);
        await _bids.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, int userId, UpdateAuctionDto dto)
    {
        var auction = await _auctions.GetByIdWithBidsAsync(id);
        if (auction is null) throw new KeyNotFoundException("Auction not found");

        if (auction.CreatedByUserId != userId)
            throw new UnauthorizedAccessException("You can only update your own auctions.");

        if (!auction.IsActive) throw new InvalidOperationException("Auction is inactive");

        if (auction.Bids.Any() && dto.StartingPrice != auction.StartingPrice)
            throw new InvalidOperationException("Cannot change price when bids exist");

        auction.Title = dto.Title;
        auction.Description = dto.Description;
        auction.EndAt = dto.EndAt;

        if (!auction.Bids.Any())
            auction.StartingPrice = dto.StartingPrice;

        await _auctions.SaveChangesAsync();
    }
}