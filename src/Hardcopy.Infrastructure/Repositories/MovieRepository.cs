using Hardcopy.Application.Interfaces;
using Hardcopy.Domain.Entities;
using Hardcopy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hardcopy.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Movie entity operations.
/// </summary>
public class MovieRepository : IMovieRepository
{
    private readonly HardcopyDbContext _context;

    public MovieRepository(HardcopyDbContext context)
    {
        _context = context;
    }

    public async Task<Movie?> GetByIdAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Movies
            .FirstOrDefaultAsync(m => m.Id == id && m.OwnerId == ownerId, cancellationToken);
    }

    public async Task<(List<Movie> Movies, int TotalCount)> GetAllAsync(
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
        var query = _context.Movies.Where(m => m.OwnerId == ownerId);

        // Title search (case-insensitive contains)
        if (!string.IsNullOrWhiteSpace(titleSearch))
        {
            query = query.Where(m => m.Title.Contains(titleSearch));
        }

        // Year range filter
        if (yearFrom.HasValue)
        {
            query = query.Where(m => m.ReleaseYear >= yearFrom.Value);
        }
        if (yearTo.HasValue)
        {
            query = query.Where(m => m.ReleaseYear <= yearTo.Value);
        }

        // Runtime range filter
        if (runtimeMin.HasValue)
        {
            query = query.Where(m => m.Runtime >= runtimeMin.Value);
        }
        if (runtimeMax.HasValue)
        {
            query = query.Where(m => m.Runtime <= runtimeMax.Value);
        }

        // Genre filter (OR logic - movie has ANY of the specified genres)
        if (genres != null && genres.Count > 0)
        {
            query = query.Where(m => m.Genre.Any(g => genres.Contains(g)));
        }

        // Artist filter - handled client-side because EF Core's InMemory provider (used for tests)
        // does not support JSON column queries. In production with SQL Server, we could use
        // raw SQL with JSON_VALUE/OPENJSON, but maintaining both paths adds complexity.
        // For collections of typical size (<10k movies per user), client-side filtering is acceptable.
        // TODO: Consider refactoring to use stored procedures or raw SQL for large collections.
        var movies = await query.ToListAsync(cancellationToken);

        if (artists != null && artists.Count > 0)
        {
            movies = movies.Where(m =>
            {
                if (m.Artists == null) return false;

                var allArtists = m.Artists.Actors
                    .Concat(m.Artists.Directors)
                    .Concat(m.Artists.Writers)
                    .ToList();

                // artistMatchAll: AND logic (ALL specified artists) vs OR logic (ANY of the specified artists)
                return artistMatchAll
                    ? artists.All(a => allArtists.Any(ma => ma.Contains(a, StringComparison.OrdinalIgnoreCase)))
                    : artists.Any(a => allArtists.Any(ma => ma.Contains(a, StringComparison.OrdinalIgnoreCase)));
            }).ToList();
        }

        var totalCount = movies.Count;

        // Sorting
        movies = sortBy?.ToLowerInvariant() switch
        {
            "title" => sortDescending
                ? movies.OrderByDescending(m => m.Title).ToList()
                : movies.OrderBy(m => m.Title).ToList(),
            "year" => sortDescending
                ? movies.OrderByDescending(m => m.ReleaseYear).ToList()
                : movies.OrderBy(m => m.ReleaseYear).ToList(),
            "runtime" => sortDescending
                ? movies.OrderByDescending(m => m.Runtime).ToList()
                : movies.OrderBy(m => m.Runtime).ToList(),
            "dateadded" => sortDescending
                ? movies.OrderByDescending(m => m.DateAdded).ToList()
                : movies.OrderBy(m => m.DateAdded).ToList(),
            _ => movies.OrderByDescending(m => m.DateAdded).ToList() // Default: newest first
        };

        // Pagination
        var pagedMovies = movies
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (pagedMovies, totalCount);
    }

    public async Task<Movie> CreateAsync(Movie movie, CancellationToken cancellationToken = default)
    {
        _context.Movies.Add(movie);
        await _context.SaveChangesAsync(cancellationToken);
        return movie;
    }

    public async Task<Movie> UpdateAsync(Movie movie, CancellationToken cancellationToken = default)
    {
        _context.Movies.Update(movie);
        await _context.SaveChangesAsync(cancellationToken);
        return movie;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default)
    {
        var movie = await GetByIdAsync(id, ownerId, cancellationToken);
        if (movie == null) return false;

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<string>> GetDistinctGenresAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        var movies = await _context.Movies
            .Where(m => m.OwnerId == ownerId)
            .Select(m => m.Genre)
            .ToListAsync(cancellationToken);

        return movies
            .SelectMany(g => g)
            .Distinct()
            .OrderBy(g => g)
            .ToList();
    }

    public async Task<List<string>> GetDistinctArtistsAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        var movies = await _context.Movies
            .Where(m => m.OwnerId == ownerId && m.Artists != null)
            .Select(m => m.Artists)
            .ToListAsync(cancellationToken);

        return movies
            .Where(a => a != null)
            .SelectMany(a => a!.Actors.Concat(a.Directors).Concat(a.Writers))
            .Distinct()
            .OrderBy(a => a)
            .ToList();
    }
}
