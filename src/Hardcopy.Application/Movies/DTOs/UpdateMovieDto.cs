namespace Hardcopy.Application.Movies.DTOs;

/// <summary>
/// DTO for updating an existing movie.
/// </summary>
public class UpdateMovieDto
{
    public string Title { get; set; } = string.Empty;
    public int? ReleaseYear { get; set; }
    public int? Runtime { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public MovieArtistsDto? Artists { get; set; }
    public List<string>? Genre { get; set; }
    public Dictionary<string, object>? AdditionalDetails { get; set; }
}
