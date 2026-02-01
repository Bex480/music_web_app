using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicWebApp.Services.Interfaces;

namespace MusicWebApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoriteController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;
    private readonly IJamendoService _jamendoService;

    public FavoriteController(IFavoriteService favoriteService, IJamendoService jamendoService)
    {
        _favoriteService = favoriteService;
        _jamendoService = jamendoService;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim!);
    }

    [HttpPost("{trackId}")]
    public async Task<IActionResult> AddFavorite(string trackId)
    {
        try
        {
            var userId = GetUserId();
            var result = await _favoriteService.AddFavoriteAsync(userId, trackId);

            if (!result)
                return BadRequest(new { message = "Track already in favorites" });

            return Ok(new { message = "Added to favorites" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error adding favorite", error = ex.Message });
        }
    }

    [HttpDelete("{trackId}")]
    public async Task<IActionResult> RemoveFavorite(string trackId)
    {
        try
        {
            var userId = GetUserId();
            var result = await _favoriteService.RemoveFavoriteAsync(userId, trackId);

            if (!result)
                return NotFound(new { message = "Favorite not found" });

            return Ok(new { message = "Removed from favorites" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error removing favorite", error = ex.Message });
        }
    }

    [HttpGet("check/{trackId}")]
    public async Task<IActionResult> CheckFavorite(string trackId)
    {
        try
        {
            var userId = GetUserId();
            var isFavorite = await _favoriteService.IsFavoriteAsync(userId, trackId);
            return Ok(new { isFavorite });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error checking favorite", error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetFavorites()
    {
        try
        {
            var userId = GetUserId();
            var trackIds = await _favoriteService.GetUserFavoriteTrackIdsAsync(userId);

            if (trackIds.Count == 0)
                return Ok(new List<object>());

            var tracks = new List<object>();
            foreach (var trackId in trackIds)
            {
                var track = await _jamendoService.GetTrackAsync(trackId);
                if (track != null)
                    tracks.Add(track);
            }

            return Ok(tracks);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error fetching favorites", error = ex.Message });
        }
    }
}
