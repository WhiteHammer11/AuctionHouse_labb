namespace AuctionHouse_labb.Core.Dtos.Auth
{
    public record ChangePasswordRequest(string CurrentPassword, string NewPassword)
    {
    }
}
