namespace AuctionHouse_labb.Core.Entities
{
    public class Auction
    {

        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;

        public decimal StartingPrice { get; set; }

        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }

        public bool IsActive { get; set; } = true;

        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;

        public List<Bid> Bids { get; set; } = new();
    }
}
