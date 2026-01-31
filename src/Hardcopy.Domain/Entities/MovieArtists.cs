namespace Hardcopy.Domain.Entities;

/// <summary>
/// Value object representing the artists associated with a movie.
/// Stored as JSON in the database.
/// </summary>
public class MovieArtists
{
    public List<string> Actors { get; set; } = new();
    public List<string> Directors { get; set; } = new();
    public List<string> Writers { get; set; } = new();
}
