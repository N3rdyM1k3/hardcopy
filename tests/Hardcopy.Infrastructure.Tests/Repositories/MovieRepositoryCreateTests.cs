using FluentAssertions;
using Hardcopy.Domain.Entities;
using Hardcopy.Infrastructure.Repositories;

namespace Hardcopy.Infrastructure.Tests.Repositories;

public class MovieRepositoryCreateTests
{
    [Fact]
    public async Task CreateAsync_ValidMovie_PersistsAndReturnsMovie()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var repository = new MovieRepository(context);
        var ownerId = Guid.NewGuid();
        var movie = new Movie
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Title = "The Matrix",
            ReleaseYear = 1999,
            Runtime = 136,
            ImageUrl = "https://example.com/matrix.jpg",
            Description = "A computer hacker learns about the true nature of reality.",
            Genre = new List<string> { "Action", "Sci-Fi" },
            Artists = new MovieArtists
            {
                Actors = new List<string> { "Keanu Reeves", "Laurence Fishburne" },
                Directors = new List<string> { "Lana Wachowski", "Lilly Wachowski" },
                Writers = new List<string> { "Lana Wachowski", "Lilly Wachowski" }
            },
            DateAdded = DateTime.UtcNow
        };

        // Act
        var result = await repository.CreateAsync(movie);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Title.Should().Be("The Matrix");
        result.OwnerId.Should().Be(ownerId);

        // Verify persistence
        var retrieved = await repository.GetByIdAsync(result.Id, ownerId);
        retrieved.Should().NotBeNull();
        retrieved!.Title.Should().Be("The Matrix");
    }

    [Fact]
    public async Task CreateAsync_MinimalMovie_PersistsSuccessfully()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var repository = new MovieRepository(context);
        var ownerId = Guid.NewGuid();
        var movie = new Movie
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Title = "Test Movie",
            DateAdded = DateTime.UtcNow
        };

        // Act
        var result = await repository.CreateAsync(movie);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Test Movie");
        result.ReleaseYear.Should().BeNull();
        result.Runtime.Should().BeNull();
        result.Artists.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_MovieWithAllOptionalFields_PersistsAllFields()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var repository = new MovieRepository(context);
        var ownerId = Guid.NewGuid();
        var additionalDetails = new Dictionary<string, object> { { "imdbID", "tt0133093" } };
        var movie = new Movie
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Title = "The Matrix",
            ReleaseYear = 1999,
            Runtime = 136,
            ImageUrl = "https://example.com/matrix.jpg",
            Description = "A groundbreaking sci-fi film.",
            Genre = new List<string> { "Action", "Sci-Fi" },
            Artists = new MovieArtists
            {
                Actors = new List<string> { "Keanu Reeves" },
                Directors = new List<string> { "Lana Wachowski" },
                Writers = new List<string> { "Lilly Wachowski" }
            },
            AdditionalDetails = additionalDetails,
            DateAdded = DateTime.UtcNow
        };

        // Act
        var result = await repository.CreateAsync(movie);

        // Assert
        var retrieved = await repository.GetByIdAsync(result.Id, ownerId);
        retrieved.Should().NotBeNull();
        retrieved!.Title.Should().Be("The Matrix");
        retrieved.ReleaseYear.Should().Be(1999);
        retrieved.Runtime.Should().Be(136);
        retrieved.ImageUrl.Should().Be("https://example.com/matrix.jpg");
        retrieved.Description.Should().Be("A groundbreaking sci-fi film.");
        retrieved.Genre.Should().BeEquivalentTo(new[] { "Action", "Sci-Fi" });
        retrieved.Artists.Should().NotBeNull();
        retrieved.Artists!.Actors.Should().Contain("Keanu Reeves");
        retrieved.Artists.Directors.Should().Contain("Lana Wachowski");
        retrieved.Artists.Writers.Should().Contain("Lilly Wachowski");
    }

    [Fact]
    public async Task CreateAsync_DuplicateTitleForSameOwner_AllowsBothMovies()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var repository = new MovieRepository(context);
        var ownerId = Guid.NewGuid();
        var movie1 = new Movie
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Title = "Duplicate Title",
            DateAdded = DateTime.UtcNow
        };
        var movie2 = new Movie
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Title = "Duplicate Title",
            DateAdded = DateTime.UtcNow
        };

        // Act
        var result1 = await repository.CreateAsync(movie1);
        var result2 = await repository.CreateAsync(movie2);

        // Assert - duplicate titles are allowed
        result1.Id.Should().NotBe(result2.Id);
        result1.Title.Should().Be(result2.Title);
    }

    [Fact]
    public async Task CreateAsync_SameTitleDifferentOwners_CreatesForEachOwner()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var repository = new MovieRepository(context);
        var owner1 = Guid.NewGuid();
        var owner2 = Guid.NewGuid();
        var movie1 = new Movie
        {
            Id = Guid.NewGuid(),
            OwnerId = owner1,
            Title = "Shared Title",
            DateAdded = DateTime.UtcNow
        };
        var movie2 = new Movie
        {
            Id = Guid.NewGuid(),
            OwnerId = owner2,
            Title = "Shared Title",
            DateAdded = DateTime.UtcNow
        };

        // Act
        await repository.CreateAsync(movie1);
        await repository.CreateAsync(movie2);

        // Assert
        var retrieved1 = await repository.GetByIdAsync(movie1.Id, owner1);
        var retrieved2 = await repository.GetByIdAsync(movie2.Id, owner2);
        retrieved1.Should().NotBeNull();
        retrieved2.Should().NotBeNull();

        // Owner 1 cannot see owner 2's movie
        var crossRetrieve = await repository.GetByIdAsync(movie2.Id, owner1);
        crossRetrieve.Should().BeNull();
    }
}
