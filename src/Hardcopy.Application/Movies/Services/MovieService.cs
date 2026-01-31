using Hardcopy.Application.Common;
using Hardcopy.Application.Interfaces;
using Hardcopy.Application.Movies.DTOs;
using Hardcopy.Application.Movies.Validators;
using Hardcopy.Domain.Entities;

namespace Hardcopy.Application.Movies.Services;

/// <summary>
/// Service implementation for movie business operations.
/// </summary>
public class MovieService : IMovieService
{
    private readonly IMovieRepository _repository;
    private readonly CreateMovieValidator _createValidator;

    public MovieService(IMovieRepository repository)
    {
        _repository = repository;
        _createValidator = new CreateMovieValidator();
    }

    public async Task<MovieDto?> GetByIdAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default)
    {
        var movie = await _repository.GetByIdAsync(id, ownerId, cancellationToken);
        return movie == null ? null : MapToDto(movie);
    }

    public async Task<PagedResult<MovieListItemDto>> GetAllAsync(
        Guid ownerId,
        int page,
        int pageSize,
        string? titleSearch = null,
        int? yearFrom = null,
        int? yearTo = null,
        int? runtimeMin = null,
        int? runtimeMax = null,
        List<string>? genres = null,
        List<string>? artists = null,
        bool artistMatchAll = false,
        string? sortBy = null,
        bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var (movies, totalCount) = await _repository.GetAllAsync(
            ownerId, page, pageSize, titleSearch, yearFrom, yearTo,
            runtimeMin, runtimeMax, genres, artists, artistMatchAll,
            sortBy, sortDescending, cancellationToken);

        return new PagedResult<MovieListItemDto>
        {
            Items = movies.Select(MapToListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<MovieDto> CreateAsync(CreateMovieDto dto, Guid ownerId, CancellationToken cancellationToken = default)
    {
        var validationResult = _createValidator.Validate(dto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var movie = new Movie
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Title = dto.Title,
            ReleaseYear = dto.ReleaseYear,
            Runtime = dto.Runtime,
            ImageUrl = dto.ImageUrl,
            Description = dto.Description,
            Genre = dto.Genre ?? new List<string>(),
            Artists = dto.Artists == null ? null : new MovieArtists
            {
                Actors = dto.Artists.Actors ?? new List<string>(),
                Directors = dto.Artists.Directors ?? new List<string>(),
                Writers = dto.Artists.Writers ?? new List<string>()
            },
            AdditionalDetails = dto.AdditionalDetails,
            DateAdded = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(movie, cancellationToken);
        return MapToDto(created);
    }

    public async Task<MovieDto?> UpdateAsync(Guid id, UpdateMovieDto dto, Guid ownerId, CancellationToken cancellationToken = default)
    {
        var movie = await _repository.GetByIdAsync(id, ownerId, cancellationToken);
        if (movie == null) return null;

        movie.Title = dto.Title;
        movie.ReleaseYear = dto.ReleaseYear;
        movie.Runtime = dto.Runtime;
        movie.ImageUrl = dto.ImageUrl;
        movie.Description = dto.Description;
        movie.Genre = dto.Genre ?? new List<string>();
        movie.Artists = dto.Artists == null ? null : new MovieArtists
        {
            Actors = dto.Artists.Actors ?? new List<string>(),
            Directors = dto.Artists.Directors ?? new List<string>(),
            Writers = dto.Artists.Writers ?? new List<string>()
        };
        movie.AdditionalDetails = dto.AdditionalDetails;
        movie.DateModified = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(movie, cancellationToken);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(id, ownerId, cancellationToken);
    }

    public async Task<List<string>> GetDistinctGenresAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _repository.GetDistinctGenresAsync(ownerId, cancellationToken);
    }

    public async Task<List<string>> GetDistinctArtistsAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _repository.GetDistinctArtistsAsync(ownerId, cancellationToken);
    }

    private static MovieDto MapToDto(Movie movie)
    {
        return new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            ReleaseYear = movie.ReleaseYear,
            Runtime = movie.Runtime,
            ImageUrl = movie.ImageUrl,
            Description = movie.Description,
            Genre = movie.Genre,
            Artists = movie.Artists == null ? null : new MovieArtistsDto
            {
                Actors = movie.Artists.Actors,
                Directors = movie.Artists.Directors,
                Writers = movie.Artists.Writers
            },
            AdditionalDetails = movie.AdditionalDetails,
            DateAdded = movie.DateAdded,
            DateModified = movie.DateModified
        };
    }

    private static MovieListItemDto MapToListItemDto(Movie movie)
    {
        return new MovieListItemDto
        {
            Id = movie.Id,
            Title = movie.Title,
            ReleaseYear = movie.ReleaseYear,
            Runtime = movie.Runtime,
            ImageUrl = movie.ImageUrl,
            Genre = movie.Genre,
            DateAdded = movie.DateAdded
        };
    }
}

/// <summary>
/// Exception thrown when validation fails.
/// </summary>
public class ValidationException : Exception
{
    public List<string> Errors { get; }

    public ValidationException(List<string> errors)
        : base(string.Join("; ", errors))
    {
        Errors = errors;
    }
}
