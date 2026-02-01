using Microsoft.EntityFrameworkCore;
using MusicWebApp.Database;
using MusicWebApp.Database.Entities;
using MusicWebApp.Services.Interfaces;

namespace MusicWebApp.Services.Implementations;

public class FavoriteService : IFavoriteService
{
    private readonly MusicWebAppDbContext _context;

    public FavoriteService(MusicWebAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> AddFavoriteAsync(int userId, string trackId)
    {
        var exists = await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.TrackId == trackId);

        if (exists)
            return false;

        var favorite = new Favorite
        {
            UserId = userId,
            TrackId = trackId
        };

        _context.Favorites.Add(favorite);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveFavoriteAsync(int userId, string trackId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.TrackId == trackId);

        if (favorite == null)
            return false;

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsFavoriteAsync(int userId, string trackId)
    {
        return await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.TrackId == trackId);
    }

    public async Task<List<string>> GetUserFavoriteTrackIdsAsync(int userId)
    {
        return await _context.Favorites
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.Id)
            .Select(f => f.TrackId)
            .ToListAsync();
    }
}
