
namespace MusicWebApp.Database.Entities;

public class Favorite
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public required string TrackId { get; set; }
}
