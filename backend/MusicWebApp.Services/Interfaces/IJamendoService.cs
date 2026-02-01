using MusicWebApp.Services.DTOs.Responses;

namespace MusicWebApp.Services.Interfaces;

public interface IJamendoService
{
    Task<List<TrackResponse>> GetTopTracksOfWeekAsync(int limit = 10);
    Task<List<TrackResponse>> GetSimilarTracksAsync(string trackId, int limit = 10);
    Task<TrackResponse?> GetTrackAsync(string trackId);
    Task<List<TrackResponse>> SearchTracksAsync(string query, int limit = 20);
}
