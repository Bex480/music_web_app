using System.Text.Json;
using Microsoft.Extensions.Configuration;
using MusicWebApp.Services.DTOs.Jamendo;
using MusicWebApp.Services.DTOs.Responses;
using MusicWebApp.Services.Interfaces;
using MusicWebApp.Services.Models.Jamendo;

namespace MusicWebApp.Services.Implementations;

public class JamendoService : IJamendoService
{
    private readonly HttpClient _httpClient;
    private readonly string _clientId;
    private readonly string _baseUrl;

    public JamendoService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _clientId = configuration["Jamendo:ClientId"] ?? "";
        _baseUrl = configuration["Jamendo:BaseUrl"] ?? "https://api.jamendo.com/v3.0";
    }

    public async Task<List<TrackResponse>> GetTopTracksOfWeekAsync(int limit = 10)
    {
        var url = $"{_baseUrl}/tracks/?client_id={_clientId}&format=json&limit={limit}&order=popularity_week";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var jamendoResponse = JsonSerializer.Deserialize<JamendoApiResponse<JamendoTrack>>(content);

        if (jamendoResponse?.Results == null)
            return new List<TrackResponse>();

        return jamendoResponse.Results.Select(track => new TrackResponse
        {
            Id = track.Id,
            Name = track.Name,
            ArtistName = track.ArtistName,
            Duration = track.Duration,
            AudioUrl = track.Audio,
            ImageUrl = track.Image,
            AudioDownloadAllowed = track.AudioDownloadAllowed
        }).ToList();
    }

    public async Task<List<TrackResponse>> SearchTracksAsync(string query, int limit = 20)
    {
        var url = string.IsNullOrWhiteSpace(query)
            ? $"{_baseUrl}/tracks/?client_id={_clientId}&format=json&limit={limit}&order=releasedate_desc"
            : $"{_baseUrl}/tracks/?client_id={_clientId}&format=json&search={Uri.EscapeDataString(query)}&limit={limit}&searchmode=tag+track+artist";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var jamendoResponse = JsonSerializer.Deserialize<JamendoApiResponse<JamendoTrack>>(content);

        if (jamendoResponse?.Results == null)
            return new List<TrackResponse>();

        return jamendoResponse.Results.Select(track => new TrackResponse
        {
            Id = track.Id,
            Name = track.Name,
            ArtistName = track.ArtistName,
            Duration = track.Duration,
            AudioUrl = track.Audio,
            ImageUrl = track.Image,
            AudioDownloadAllowed = track.AudioDownloadAllowed
        }).ToList();
    }

    public async Task<List<TrackResponse>> GetSimilarTracksAsync(string trackId, int limit = 10)
    {
        var trackUrl = $"{_baseUrl}/tracks/?client_id={_clientId}&format=json&id={trackId}&include=musicinfo";
        var trackResponse = await _httpClient.GetAsync(trackUrl);
        trackResponse.EnsureSuccessStatusCode();

        var trackContent = await trackResponse.Content.ReadAsStringAsync();
        var trackData = JsonSerializer.Deserialize<JamendoApiResponse<JamendoTrack>>(trackContent);

        if (trackData?.Results == null || !trackData.Results.Any())
            return new List<TrackResponse>();

        var track = trackData.Results.First();

        var tags = new List<string>();

        if (track.MusicInfo?.Tags != null)
        {
            tags.AddRange(track.MusicInfo.Tags.Genres.Take(3));
            tags.AddRange(track.MusicInfo.Tags.Instruments.Take(2));
            tags.AddRange(track.MusicInfo.Tags.VarTags.Take(2));
        }

        if (!tags.Any())
        {
            tags.Add(track.ArtistName);
        }

        var searchTags = string.Join(" ", tags);
        var searchUrl = $"{_baseUrl}/tracks/?client_id={_clientId}&format=json&fuzzytags={Uri.EscapeDataString(searchTags)}&limit={limit + 5}&include=musicinfo";

        var searchResponse = await _httpClient.GetAsync(searchUrl);
        searchResponse.EnsureSuccessStatusCode();

        var searchContent = await searchResponse.Content.ReadAsStringAsync();
        var similarTracks = JsonSerializer.Deserialize<JamendoApiResponse<JamendoTrack>>(searchContent);

        if (similarTracks?.Results == null)
            return new List<TrackResponse>();

        return similarTracks.Results
            .Where(t => t.Id != trackId)
            .Take(limit)
            .Select(t => new TrackResponse
            {
                Id = t.Id,
                Name = t.Name,
                ArtistName = t.ArtistName,
                Duration = t.Duration,
                AudioUrl = t.Audio,
                ImageUrl = t.Image,
                AudioDownloadAllowed = t.AudioDownloadAllowed
            })
            .ToList();
    }

    public async Task<TrackResponse?> GetTrackAsync(string trackId)
    {
        var url = $"{_baseUrl}/tracks/?client_id={_clientId}&format=json&id={trackId}&include=musicinfo&imagesize=600";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var jamendoResponse = JsonSerializer.Deserialize<JamendoApiResponse<JamendoTrack>>(content);

        if (jamendoResponse?.Results == null || !jamendoResponse.Results.Any())
            return null;

        var track = jamendoResponse.Results.First();

        return new TrackResponse
        {
            Id = track.Id,
            Name = track.Name,
            ArtistName = track.ArtistName,
            Duration = track.Duration,
            AudioUrl = track.Audio,
            ImageUrl = track.Image,
            AudioDownloadAllowed = track.AudioDownloadAllowed
        };
    }

}
