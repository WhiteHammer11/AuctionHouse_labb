namespace AuctionHouse_labb.Core.Interfaces;

public interface IAdminService
{
    Task DisableAuctionAsync(int id);
    Task DisableUserAsync(int id);
}