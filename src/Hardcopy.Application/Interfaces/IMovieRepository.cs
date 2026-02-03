using Hardcopy.Domain.Entities;

namespace Hardcopy.Application.Interfaces;

/// <summary>
/// Repository interface for Movie entity operations.
/// </summary>
public interface IMovieRepository
{
    Task<Movie?> GetByIdAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default);
    Task<(List<Movie> Movies, int TotalCount)> GetAllAsync(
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
    Task<Movie> CreateAsync(Movie movie, CancellationToken cancellationToken = default);
    Task<Movie> UpdateAsync(Movie movie, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<string>> GetDistinctGenresAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<string>> GetDistinctArtistsAsync(Guid ownerId, CancellationToken cancellationToken = default);
}
