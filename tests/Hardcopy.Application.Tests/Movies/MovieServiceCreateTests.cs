using FluentAssertions;
using Hardcopy.Application.Interfaces;
using Hardcopy.Application.Movies.DTOs;
using Hardcopy.Application.Movies.Services;
using Hardcopy.Domain.Entities;
using Moq;

namespace Hardcopy.Application.Tests.Movies;

public class MovieServiceCreateTests
{
    private readonly Mock<IMovieRepository> _repositoryMock;
    private readonly MovieService _service;

    public MovieServiceCreateTests()
    {
        _repositoryMock = new Mock<IMovieRepository>();
        _service = new MovieService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidMovie_ReturnsCreatedMovie()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var dto = new CreateMovieDto
        {
            Title = "The Matrix",
            ReleaseYear = 1999,
            Runtime = 136
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Movie>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie movie, CancellationToken _) => movie);

        // Act
        var result = await _service.CreateAsync(dto, ownerId);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("The Matrix");
        result.ReleaseYear.Should().Be(1999);
        result.Runtime.Should().Be(136);
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateAsync_MinimalMovie_SetsDefaultsAndReturnsMovie()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var dto = new CreateMovieDto { Title = "Test Movie" };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Movie>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie movie, CancellationToken _) => movie);

        // Act
        var result = await _service.CreateAsync(dto, ownerId);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Test Movie");
        result.ReleaseYear.Should().BeNull();
        result.Runtime.Should().BeNull();
        result.Genre.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateAsync_MovieWithArtists_MapsArtistsCorrectly()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var dto = new CreateMovieDto
        {
            Title = "The Matrix",
            Artists = new MovieArtistsDto
            {
                Actors = new List<string> { "Keanu Reeves" },
                Directors = new List<string> { "Lana Wachowski" },
                Writers = new List<string> { "Lilly Wachowski" }
            }
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Movie>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie movie, CancellationToken _) => movie);

        // Act
        var result = await _service.CreateAsync(dto, ownerId);

        // Assert
        result.Artists.Should().NotBeNull();
        result.Artists!.Actors.Should().Contain("Keanu Reeves");
        result.Artists.Directors.Should().Contain("Lana Wachowski");
        result.Artists.Writers.Should().Contain("Lilly Wachowski");
    }

    [Fact]
    public async Task CreateAsync_MovieWithGenres_MapsGenresCorrectly()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var dto = new CreateMovieDto
        {
            Title = "The Matrix",
            Genre = new List<string> { "Action", "Sci-Fi" }
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Movie>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie movie, CancellationToken _) => movie);

        // Act
        var result = await _service.CreateAsync(dto, ownerId);

        // Assert
        result.Genre.Should().BeEquivalentTo(new[] { "Action", "Sci-Fi" });
    }

    [Fact]
    public async Task CreateAsync_InvalidTitle_ThrowsValidationException()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var dto = new CreateMovieDto { Title = "" };

        // Act
        var act = () => _service.CreateAsync(dto, ownerId);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .Where(e => e.Errors.Contains("Title is required."));
    }

    [Fact]
    public async Task CreateAsync_TitleTooLong_ThrowsValidationException()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var dto = new CreateMovieDto { Title = new string('A', 501) };

        // Act
        var act = () => _service.CreateAsync(dto, ownerId);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .Where(e => e.Errors.Contains("Title must not exceed 500 characters."));
    }

    [Fact]
    public async Task CreateAsync_ValidMovie_SetsDateAdded()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var dto = new CreateMovieDto { Title = "Test" };
        var beforeCreate = DateTime.UtcNow;

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Movie>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie movie, CancellationToken _) => movie);

        // Act
        var result = await _service.CreateAsync(dto, ownerId);

        // Assert
        result.DateAdded.Should().BeOnOrAfter(beforeCreate);
        result.DateAdded.Should().BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public async Task CreateAsync_ValidMovie_CallsRepositoryWithCorrectOwnerId()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var dto = new CreateMovieDto { Title = "Test" };
        Movie? capturedMovie = null;

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Movie>(), It.IsAny<CancellationToken>()))
            .Callback<Movie, CancellationToken>((m, _) => capturedMovie = m)
            .ReturnsAsync((Movie movie, CancellationToken _) => movie);

        // Act
        await _service.CreateAsync(dto, ownerId);

        // Assert
        capturedMovie.Should().NotBeNull();
        capturedMovie!.OwnerId.Should().Be(ownerId);
    }

    [Fact]
    public async Task CreateAsync_MovieWithAdditionalDetails_PersistsDetails()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var dto = new CreateMovieDto
        {
            Title = "Test",
            AdditionalDetails = new Dictionary<string, object> { { "imdbID", "tt0133093" } }
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Movie>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie movie, CancellationToken _) => movie);

        // Act
        var result = await _service.CreateAsync(dto, ownerId);

        // Assert
        result.AdditionalDetails.Should().NotBeNull();
        result.AdditionalDetails!.Should().ContainKey("imdbID");
    }
}
