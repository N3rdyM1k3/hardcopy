using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Hardcopy.Application.Movies.DTOs;

namespace Hardcopy.Api.Tests.Controllers;

public class MoviesControllerCreateTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public MoviesControllerCreateTests(CustomWebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Create_ValidMovie_Returns201Created()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "The Matrix",
            ReleaseYear = 1999,
            Runtime = 136
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var movie = await response.Content.ReadFromJsonAsync<MovieDto>();
        movie.Should().NotBeNull();
        movie!.Title.Should().Be("The Matrix");
        movie.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Create_ValidMovie_ReturnsLocationHeader()
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "Test Movie" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", dto);

        // Assert
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().ToLower().Should().Contain("/api/v1/movies/");
    }

    [Fact]
    public async Task Create_MinimalMovie_Returns201Created()
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "Minimal Movie" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var movie = await response.Content.ReadFromJsonAsync<MovieDto>();
        movie.Should().NotBeNull();
        movie!.Title.Should().Be("Minimal Movie");
        movie.ReleaseYear.Should().BeNull();
        movie.Runtime.Should().BeNull();
    }

    [Fact]
    public async Task Create_EmptyTitle_Returns400BadRequest()
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_TitleTooLong_Returns400BadRequest()
    {
        // Arrange
        var dto = new CreateMovieDto { Title = new string('A', 501) };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_MovieWithAllFields_PersistsAllFields()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Full Movie",
            ReleaseYear = 2020,
            Runtime = 120,
            ImageUrl = "https://example.com/image.jpg",
            Description = "A test movie with all fields.",
            Genre = new List<string> { "Action", "Drama" },
            Artists = new MovieArtistsDto
            {
                Actors = new List<string> { "Actor 1", "Actor 2" },
                Directors = new List<string> { "Director 1" },
                Writers = new List<string> { "Writer 1" }
            },
            AdditionalDetails = new Dictionary<string, object> { { "imdbID", "tt1234567" } }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var movie = await response.Content.ReadFromJsonAsync<MovieDto>();
        movie.Should().NotBeNull();
        movie!.Title.Should().Be("Full Movie");
        movie.ReleaseYear.Should().Be(2020);
        movie.Runtime.Should().Be(120);
        movie.ImageUrl.Should().Be("https://example.com/image.jpg");
        movie.Description.Should().Be("A test movie with all fields.");
        movie.Genre.Should().BeEquivalentTo(new[] { "Action", "Drama" });
        movie.Artists.Should().NotBeNull();
        movie.Artists!.Actors.Should().Contain("Actor 1");
    }

    [Fact]
    public async Task Create_ThenGet_RetrievesCreatedMovie()
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "Retrievable Movie" };

        // Act - Create
        var createResponse = await _client.PostAsJsonAsync("/api/v1/movies", dto);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdMovie = await createResponse.Content.ReadFromJsonAsync<MovieDto>();

        // Act - Get using the Location header URL for correct casing
        var locationUrl = createResponse.Headers.Location!.ToString();
        var getResponse = await _client.GetAsync(locationUrl);

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var retrievedMovie = await getResponse.Content.ReadFromJsonAsync<MovieDto>();
        retrievedMovie.Should().NotBeNull();
        retrievedMovie!.Title.Should().Be("Retrievable Movie");
        retrievedMovie.Id.Should().Be(createdMovie!.Id);
    }

    [Fact]
    public async Task Create_InvalidReleaseYear_Returns400BadRequest()
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "Test", ReleaseYear = 1700 };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_InvalidRuntime_Returns400BadRequest()
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "Test", Runtime = 0 };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
