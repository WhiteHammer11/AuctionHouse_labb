namespace AuctionHouse_labb.Core.Dtos.Auth
{
    public record AuthResponse(string Token, int UserId, string Name, string Role)
    {
    }
}
