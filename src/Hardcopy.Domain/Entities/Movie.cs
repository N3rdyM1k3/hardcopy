namespace Hardcopy.Domain.Entities;

/// <summary>
/// Represents a movie in a user's physical media collection.
/// </summary>
public class Movie
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int? ReleaseYear { get; set; }
    public int? Runtime { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public MovieArtists? Artists { get; set; }
    public List<string> Genre { get; set; } = new();
    public Dictionary<string, object>? AdditionalDetails { get; set; }
    public DateTime DateAdded { get; set; }
    public DateTime? DateModified { get; set; }
}
