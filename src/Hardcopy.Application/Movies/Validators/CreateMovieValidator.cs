using Hardcopy.Application.Movies.DTOs;

namespace Hardcopy.Application.Movies.Validators;

/// <summary>
/// Validation result for movie creation.
/// </summary>
public class ValidationResult
{
    public bool IsValid => Errors.Count == 0;
    public List<string> Errors { get; } = new();

    public void AddError(string error) => Errors.Add(error);
}

/// <summary>
/// Validator for CreateMovieDto.
/// </summary>
public class CreateMovieValidator
{
    private const int MaxTitleLength = 500;
    private const int MaxDescriptionLength = 4000;
    private const int MaxImageUrlLength = 2048;
    private const int MaxArtistNameLength = 200;
    private const int MaxGenreNameLength = 50;
    private const int MinReleaseYear = 1800;
    private const int MaxReleaseYear = 2100;
    private const int MinRuntime = 1;
    private const int MaxRuntime = 2000;

    public ValidationResult Validate(CreateMovieDto dto)
    {
        var result = new ValidationResult();

        // Title validation
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            result.AddError("Title is required.");
        }
        else if (dto.Title.Length > MaxTitleLength)
        {
            result.AddError($"Title must not exceed {MaxTitleLength} characters.");
        }

        // Release year validation
        if (dto.ReleaseYear.HasValue)
        {
            if (dto.ReleaseYear < MinReleaseYear || dto.ReleaseYear > MaxReleaseYear)
            {
                result.AddError($"Release year must be between {MinReleaseYear} and {MaxReleaseYear}.");
            }
        }

        // Runtime validation
        if (dto.Runtime.HasValue)
        {
            if (dto.Runtime < MinRuntime || dto.Runtime > MaxRuntime)
            {
                result.AddError($"Runtime must be between {MinRuntime} and {MaxRuntime} minutes.");
            }
        }

        // Image URL validation
        if (!string.IsNullOrEmpty(dto.ImageUrl))
        {
            if (dto.ImageUrl.Length > MaxImageUrlLength)
            {
                result.AddError($"Image URL must not exceed {MaxImageUrlLength} characters.");
            }
            else if (!Uri.TryCreate(dto.ImageUrl, UriKind.Absolute, out var uri) ||
                     (uri.Scheme != "http" && uri.Scheme != "https"))
            {
                result.AddError("Image URL must be a valid HTTP or HTTPS URL.");
            }
        }

        // Description validation
        if (!string.IsNullOrEmpty(dto.Description) && dto.Description.Length > MaxDescriptionLength)
        {
            result.AddError($"Description must not exceed {MaxDescriptionLength} characters.");
        }

        // Genre validation
        if (dto.Genre != null)
        {
            foreach (var genre in dto.Genre)
            {
                if (string.IsNullOrWhiteSpace(genre))
                {
                    result.AddError("Genre names cannot be empty.");
                    break;
                }
                if (genre.Length > MaxGenreNameLength)
                {
                    result.AddError($"Genre names must not exceed {MaxGenreNameLength} characters.");
                    break;
                }
            }
        }

        // Artists validation
        if (dto.Artists != null)
        {
            ValidateArtistList(dto.Artists.Actors, "Actor", result);
            ValidateArtistList(dto.Artists.Directors, "Director", result);
            ValidateArtistList(dto.Artists.Writers, "Writer", result);
        }

        return result;
    }

    private void ValidateArtistList(List<string>? artists, string artistType, ValidationResult result)
    {
        if (artists == null) return;

        foreach (var artist in artists)
        {
            if (string.IsNullOrWhiteSpace(artist))
            {
                result.AddError($"{artistType} names cannot be empty.");
                return;
            }
            if (artist.Length > MaxArtistNameLength)
            {
                result.AddError($"{artistType} names must not exceed {MaxArtistNameLength} characters.");
                return;
            }
        }
    }
}
