namespace AuctionHouse_labb.Core.Entities
{
    public class User
    {

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        public string Role { get; set; } = "User"; // "User" or "Admin"
        public bool IsActive { get; set; } = true;
        public List<Auction> Auctions { get; set; } = new();
        public List<Bid> Bids { get; set; } = new();
    }
}
