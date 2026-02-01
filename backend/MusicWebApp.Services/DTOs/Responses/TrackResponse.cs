namespace MusicWebApp.Services.DTOs.Responses;

public class TrackResponse
{
    public required string Id { get; set; }

    public required string Name { get; set; }

    public required string ArtistName { get; set; }

    public int Duration { get; set; } = 0;

    public string? AudioUrl { get; set; }

    public string? ImageUrl { get; set; }

    public bool AudioDownloadAllowed { get; set; } = false;
}
