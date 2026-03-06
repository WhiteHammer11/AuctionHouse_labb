namespace AuctionHouse_labb.Core.Dtos.Auctions
{
    public class CreateAuctionDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal StartingPrice { get; set; }
        public DateTime EndAt { get; set; }
    }
}
