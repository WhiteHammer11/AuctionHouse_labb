using AuctionHouse_labb.Core.Dtos.Bids;

namespace AuctionHouse_labb.Core.Dtos.Auctions
{
    public class AuctionDetailsDto
    {

        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal StartingPrice { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public bool IsOpen { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserId { get; set; }
        public string CreatedByName { get; set; } = null!;
        public decimal? HighestBid { get; set; }
        public BidDto? WinningBid { get; set; }
        public List<BidDto>? Bids { get; set; }
    }
}

