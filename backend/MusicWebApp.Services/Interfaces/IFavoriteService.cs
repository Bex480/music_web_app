namespace MusicWebApp.Services.Interfaces;

public interface IFavoriteService
{
    Task<bool> AddFavoriteAsync(int userId, string trackId);
    Task<bool> RemoveFavoriteAsync(int userId, string trackId);
    Task<bool> IsFavoriteAsync(int userId, string trackId);
    Task<List<string>> GetUserFavoriteTrackIdsAsync(int userId);
}
