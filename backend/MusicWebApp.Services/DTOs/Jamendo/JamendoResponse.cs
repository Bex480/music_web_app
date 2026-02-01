using System.Text.Json.Serialization;

namespace MusicWebApp.Services.Models.Jamendo;

public class JamendoApiResponse<T>
{
    [JsonPropertyName("headers")]
    public JamendoHeaders Headers { get; set; }

    [JsonPropertyName("results")]
    public List<T> Results { get; set; }
}

public class JamendoHeaders
{
    [JsonPropertyName("status")]
    public string Status { get; set; }

    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("results_count")]
    public int ResultsCount { get; set; }
}
