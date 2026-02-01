using System.Text.Json.Serialization;

namespace MusicWebApp.Services.DTOs.Jamendo;

public class JamendoTrack
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("artist_name")]
    public required string ArtistName { get; set; }

    [JsonPropertyName("duration")]
    public int Duration { get; set; }

    [JsonPropertyName("audio")]
    public string? Audio { get; set; }

    [JsonPropertyName("image")]
    public string? Image { get; set; }

    [JsonPropertyName("audiodownload_allowed")]
    public bool AudioDownloadAllowed { get; set; }

    [JsonPropertyName("musicinfo")]
    public JamendoMusicInfo? MusicInfo { get; set; }
}

public class JamendoMusicInfo
{
    [JsonPropertyName("tags")]
    public JamendoTags? Tags { get; set; }
}

public class JamendoTags
{
    [JsonPropertyName("genres")]
    public List<string> Genres { get; set; } = new();

    [JsonPropertyName("instruments")]
    public List<string> Instruments { get; set; } = new();

    [JsonPropertyName("vartags")]
    public List<string> VarTags { get; set; } = new();
}
