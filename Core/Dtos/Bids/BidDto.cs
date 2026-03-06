namespace AuctionHouse_labb.Core.Dtos.Bids
{
    public class BidDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;

        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
