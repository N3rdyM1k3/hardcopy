namespace Hardcopy.Application.Movies.DTOs;

/// <summary>
/// DTO for movie artists information.
/// </summary>
public class MovieArtistsDto
{
    public List<string> Actors { get; set; } = new();
    public List<string> Directors { get; set; } = new();
    public List<string> Writers { get; set; } = new();
}
