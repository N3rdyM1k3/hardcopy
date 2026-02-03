namespace Hardcopy.Application.Movies.DTOs;

/// <summary>
/// Lightweight DTO for movie list views.
/// </summary>
public class MovieListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int? ReleaseYear { get; set; }
    public int? Runtime { get; set; }
    public string? ImageUrl { get; set; }
    public List<string> Genre { get; set; } = new();
    public DateTime DateAdded { get; set; }
}
