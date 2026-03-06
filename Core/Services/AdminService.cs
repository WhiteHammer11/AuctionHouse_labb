using AuctionHouse_labb.Core.Interfaces;
using AuctionHouse_labb.Infrastructure.Interfaces;

namespace AuctionHouse_labb.Core.Services;

public class AdminService : IAdminService
{
    private readonly IAuctionRepository _auctions;
    private readonly IUserRepository _users;

    public AdminService(IAuctionRepository auctions, IUserRepository users)
    {
        _auctions = auctions;
        _users = users;
    }

    public async Task DisableAuctionAsync(int id)
    {
        var auction = await _auctions.GetByIdAsync(id);
        if (auction is null) throw new KeyNotFoundException("Auction not found.");

        auction.IsActive = false;
        await _auctions.SaveChangesAsync();
    }

    public async Task DisableUserAsync(int id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null) throw new KeyNotFoundException("User not found.");

        user.IsActive = false;
        await _users.SaveChangesAsync();
    }
}