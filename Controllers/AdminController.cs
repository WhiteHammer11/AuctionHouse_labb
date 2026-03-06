using AuctionHouse_labb.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuctionHouse_labb.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _admin;

    public AdminController(IAdminService admin)
    {
        _admin = admin;
    }

    [HttpPut("auctions/{id:int}/disable")]
    public async Task<IActionResult> DisableAuction(int id)
    {
        try
        {
            await _admin.DisableAuctionAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("users/{id:int}/disable")]
    public async Task<IActionResult> DisableUser(int id)
    {
        try
        {
            await _admin.DisableUserAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
