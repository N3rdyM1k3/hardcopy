namespace Hardcopy.Application.Movies.DTOs;

/// <summary>
/// Full DTO for a movie with all details.
/// </summary>
public class MovieDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int? ReleaseYear { get; set; }
    public int? Runtime { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public MovieArtistsDto? Artists { get; set; }
    public List<string> Genre { get; set; } = new();
    public Dictionary<string, object>? AdditionalDetails { get; set; }
    public DateTime DateAdded { get; set; }
    public DateTime? DateModified { get; set; }
}
