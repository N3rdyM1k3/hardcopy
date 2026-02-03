using Hardcopy.Application.Interfaces;
using Hardcopy.Application.Movies.DTOs;
using Hardcopy.Application.Movies.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hardcopy.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;
    private readonly ILogger<MoviesController> _logger;

    // TODO: Replace with actual user context from authentication
    private static Guid GetCurrentUserId() => Guid.Parse("00000000-0000-0000-0000-000000000001");

    public MoviesController(IMovieService movieService, ILogger<MoviesController> logger)
    {
        _movieService = movieService;
        _logger = logger;
    }

    /// <summary>
    /// Get all movies for the current user with optional filtering and pagination.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? titleSearch = null,
        [FromQuery] int? yearFrom = null,
        [FromQuery] int? yearTo = null,
        [FromQuery] int? runtimeMin = null,
        [FromQuery] int? runtimeMax = null,
        [FromQuery] List<string>? genres = null,
        [FromQuery] List<string>? artists = null,
        [FromQuery] bool artistMatchAll = false,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var ownerId = GetCurrentUserId();
        var result = await _movieService.GetAllAsync(
            ownerId, page, pageSize, titleSearch, yearFrom, yearTo,
            runtimeMin, runtimeMax, genres, artists, artistMatchAll,
            sortBy, sortDescending, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Get a specific movie by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var ownerId = GetCurrentUserId();
        var movie = await _movieService.GetByIdAsync(id, ownerId, cancellationToken);

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }

    /// <summary>
    /// Create a new movie in the collection.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMovieDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var ownerId = GetCurrentUserId();
            var movie = await _movieService.CreateAsync(dto, ownerId, cancellationToken);

            _logger.LogInformation("Movie created: {MovieId} - {Title}", movie.Id, movie.Title);
            return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors });
        }
    }

    /// <summary>
    /// Update an existing movie.
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMovieDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var ownerId = GetCurrentUserId();
            var movie = await _movieService.UpdateAsync(id, dto, ownerId, cancellationToken);

            if (movie == null)
            {
                return NotFound();
            }

            _logger.LogInformation("Movie updated: {MovieId} - {Title}", movie.Id, movie.Title);
            return Ok(movie);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors });
        }
    }

    /// <summary>
    /// Delete a movie from the collection.
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        var ownerId = GetCurrentUserId();
        var deleted = await _movieService.DeleteAsync(id, ownerId, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        _logger.LogInformation("Movie deleted: {MovieId}", id);
        return NoContent();
    }

    /// <summary>
    /// Get all distinct genres from the user's collection.
    /// </summary>
    [HttpGet("genres")]
    public async Task<IActionResult> GetGenres(CancellationToken cancellationToken = default)
    {
        var ownerId = GetCurrentUserId();
        var genres = await _movieService.GetDistinctGenresAsync(ownerId, cancellationToken);
        return Ok(genres);
    }

    /// <summary>
    /// Get all distinct artists from the user's collection.
    /// </summary>
    [HttpGet("artists")]
    public async Task<IActionResult> GetArtists(CancellationToken cancellationToken = default)
    {
        var ownerId = GetCurrentUserId();
        var artists = await _movieService.GetDistinctArtistsAsync(ownerId, cancellationToken);
        return Ok(artists);
    }
}
