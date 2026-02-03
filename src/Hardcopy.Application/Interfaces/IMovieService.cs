using Hardcopy.Application.Common;
using Hardcopy.Application.Movies.DTOs;

namespace Hardcopy.Application.Interfaces;

/// <summary>
/// Service interface for movie business operations.
/// </summary>
public interface IMovieService
{
    Task<MovieDto?> GetByIdAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default);
    Task<PagedResult<MovieListItemDto>> GetAllAsync(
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
        CancellationToken cancellationToken = default);
    Task<MovieDto> CreateAsync(CreateMovieDto dto, Guid ownerId, CancellationToken cancellationToken = default);
    Task<MovieDto?> UpdateAsync(Guid id, UpdateMovieDto dto, Guid ownerId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<string>> GetDistinctGenresAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<string>> GetDistinctArtistsAsync(Guid ownerId, CancellationToken cancellationToken = default);
}
