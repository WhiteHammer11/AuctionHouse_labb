using AuctionHouse_labb.Core.Dtos.Auctions;
using AuctionHouse_labb.Core.Dtos.Bids;
using AuctionHouse_labb.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuctionHouse_labb.Controllers
{
    [Route("api/auctions")]
    [ApiController]
    public class AuctionsController : ControllerBase
    {
        private readonly IAuctionService _auctions;

        public AuctionsController(IAuctionService auctions)
        {
            _auctions = auctions;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateAuctionDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var created = await _auctions.CreateAsync(userId, dto);
            return Ok(created);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? search, [FromQuery] bool includeClosed = false)
        {
            var auctions = await _auctions.GetAsync(search, includeClosed);
            return Ok(auctions);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Getdetails(int id)
        {
            try
            {
                var dto = await _auctions.GetDetailsAsync(id);
                return Ok(dto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [Authorize]
        [HttpPost("{id:int}/bids")]
        public async Task<IActionResult> PlaceBid(int id, PlaceBidDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            try
            {
                var res = await _auctions.PlaceBidAsync(id, userId, dto);
                return Ok(res);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("{auctionId:int}/bids/{bidId:int}")]
        public async Task<IActionResult> UndoBid(int auctionId, int bidId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            try
            {
                await _auctions.UndoBidAsync(auctionId, bidId, userId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateAuctionDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            try
            {
                await _auctions.UpdateAsync(id, userId, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
