using Microsoft.AspNetCore.Mvc;
using MusicWebApp.Services.Interfaces;

namespace MusicWebApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TracksController : ControllerBase
{
    private readonly IJamendoService _jamendoService;

    public TracksController(IJamendoService jamendoService)
    {
        _jamendoService = jamendoService;
    }

    [HttpGet("top-week")]
    public async Task<IActionResult> GetTopTracksOfWeek([FromQuery] int limit = 10)
    {
        try
        {
            var tracks = await _jamendoService.GetTopTracksOfWeekAsync(limit);
            return Ok(tracks);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error fetching top tracks of the week", error = ex.Message });
        }
    }

    [HttpGet("similar/{trackId}")]
    public async Task<IActionResult> GetSimilarTracks(string trackId, [FromQuery] int limit = 10)
    {
        try
        {
            var tracks = await _jamendoService.GetSimilarTracksAsync(trackId, limit);
            return Ok(tracks);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error fetching similar tracks", error = ex.Message });
        }
    }

    [HttpGet("play")]
    public async Task<IActionResult> GetTrackAsync([FromQuery] string trackId)
    {
        try
        {
            var track = await _jamendoService.GetTrackAsync(trackId);

            if (track == null)
                return NotFound(new { message = "Track not found" });

            return Ok(track);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error fetching track", error = ex.Message });
        }
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchTracks([FromQuery] string q = "", [FromQuery] int limit = 20)
    {
        try
        {
            var tracks = await _jamendoService.SearchTracksAsync(q, limit);
            return Ok(tracks);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error searching tracks", error = ex.Message });
        }
    }
}
