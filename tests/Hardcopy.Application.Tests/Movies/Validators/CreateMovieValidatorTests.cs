using FluentAssertions;
using Hardcopy.Application.Movies.DTOs;
using Hardcopy.Application.Movies.Validators;

namespace Hardcopy.Application.Tests.Movies.Validators;

public class CreateMovieValidatorTests
{
    private readonly CreateMovieValidator _validator = new();

    [Fact]
    public void Validate_ValidMovie_ReturnsValid()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "The Matrix",
            ReleaseYear = 1999,
            Runtime = 136,
            ImageUrl = "https://example.com/matrix.jpg",
            Description = "A computer hacker learns about the true nature of reality.",
            Genre = new List<string> { "Action", "Sci-Fi" },
            Artists = new MovieArtistsDto
            {
                Actors = new List<string> { "Keanu Reeves", "Laurence Fishburne" },
                Directors = new List<string> { "Lana Wachowski", "Lilly Wachowski" },
                Writers = new List<string> { "Lana Wachowski", "Lilly Wachowski" }
            }
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_MinimalValidMovie_ReturnsValid()
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "Test Movie" };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyOrWhitespaceTitle_ReturnsInvalid(string? title)
    {
        // Arrange
        var dto = new CreateMovieDto { Title = title! };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Title is required.");
    }

    [Fact]
    public void Validate_TitleExceedsMaxLength_ReturnsInvalid()
    {
        // Arrange
        var dto = new CreateMovieDto { Title = new string('A', 501) };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Title must not exceed 500 characters.");
    }

    [Theory]
    [InlineData(1799)]
    [InlineData(2101)]
    public void Validate_ReleaseYearOutOfRange_ReturnsInvalid(int year)
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "Test", ReleaseYear = year };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Release year must be between 1800 and 2100.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(2001)]
    public void Validate_RuntimeOutOfRange_ReturnsInvalid(int runtime)
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "Test", Runtime = runtime };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Runtime must be between 1 and 2000 minutes.");
    }

    [Fact]
    public void Validate_ImageUrlExceedsMaxLength_ReturnsInvalid()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Test",
            ImageUrl = "https://example.com/" + new string('a', 2030)
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Image URL must not exceed 2048 characters.");
    }

    [Theory]
    [InlineData("not-a-url")]
    [InlineData("ftp://example.com/image.jpg")]
    public void Validate_InvalidImageUrl_ReturnsInvalid(string imageUrl)
    {
        // Arrange
        var dto = new CreateMovieDto { Title = "Test", ImageUrl = imageUrl };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Image URL must be a valid HTTP or HTTPS URL.");
    }

    [Fact]
    public void Validate_DescriptionExceedsMaxLength_ReturnsInvalid()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Test",
            Description = new string('A', 4001)
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Description must not exceed 4000 characters.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyGenreName_ReturnsInvalid(string genre)
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Test",
            Genre = new List<string> { genre }
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Genre names cannot be empty.");
    }

    [Fact]
    public void Validate_GenreNameExceedsMaxLength_ReturnsInvalid()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Test",
            Genre = new List<string> { new string('A', 51) }
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Genre names must not exceed 50 characters.");
    }

    [Fact]
    public void Validate_EmptyActorName_ReturnsInvalid()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Test",
            Artists = new MovieArtistsDto { Actors = new List<string> { "" } }
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Actor names cannot be empty.");
    }

    [Fact]
    public void Validate_ActorNameExceedsMaxLength_ReturnsInvalid()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Test",
            Artists = new MovieArtistsDto { Actors = new List<string> { new string('A', 201) } }
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Actor names must not exceed 200 characters.");
    }

    [Fact]
    public void Validate_DirectorNameExceedsMaxLength_ReturnsInvalid()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Test",
            Artists = new MovieArtistsDto { Directors = new List<string> { new string('A', 201) } }
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Director names must not exceed 200 characters.");
    }

    [Fact]
    public void Validate_WriterNameExceedsMaxLength_ReturnsInvalid()
    {
        // Arrange
        var dto = new CreateMovieDto
        {
            Title = "Test",
            Artists = new MovieArtistsDto { Writers = new List<string> { new string('A', 201) } }
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain("Writer names must not exceed 200 characters.");
    }
}
