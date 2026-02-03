# Data Model: Movie Collection Management

**Feature**: 001-movie-collection
**Date**: 2026-01-31

## Entity: Movie

Represents a physical movie in a user's collection.

### SQL Schema

```sql
CREATE TABLE Movies (
    Id              UNIQUEIDENTIFIER    PRIMARY KEY DEFAULT NEWID(),
    OwnerId         UNIQUEIDENTIFIER    NOT NULL,       -- FK to Users (auth feature)

    -- Core columns (queryable/filterable)
    Title           NVARCHAR(500)       NOT NULL,
    ReleaseYear     INT                 NULL,
    Runtime         INT                 NULL,           -- Minutes
    ImageUrl        NVARCHAR(2048)      NULL,
    Description     NVARCHAR(4000)      NULL,

    -- JSON columns (flexible metadata)
    Artists         NVARCHAR(MAX)       NULL,           -- JSON: {actors:[], directors:[], writers:[]}
    Genre           NVARCHAR(MAX)       NULL,           -- JSON: ["Action", "Sci-Fi"]
    AdditionalDetails NVARCHAR(MAX)     NULL,           -- JSON: {imdbID, Rated, Awards, ...}

    -- System fields
    DateAdded       DATETIME2           NOT NULL DEFAULT GETUTCDATE(),
    DateModified    DATETIME2           NULL,

    -- Constraints
    CONSTRAINT CHK_Title_Length CHECK (LEN(Title) <= 500),
    CONSTRAINT CHK_Description_Length CHECK (LEN(Description) <= 4000),
    CONSTRAINT CHK_ImageUrl_Length CHECK (LEN(ImageUrl) <= 2048),

    -- Index for user queries
    INDEX IX_Movies_OwnerId (OwnerId),
    INDEX IX_Movies_Title (Title),
    INDEX IX_Movies_ReleaseYear (ReleaseYear)
);
```

### C# Entity

```csharp
namespace Hardcopy.Domain.Entities;

public class Movie
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }

    // Core fields
    public string Title { get; set; } = string.Empty;
    public int? ReleaseYear { get; set; }
    public int? Runtime { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }

    // JSON-backed complex types
    public MovieArtists? Artists { get; set; }
    public List<string> Genre { get; set; } = new();
    public Dictionary<string, object>? AdditionalDetails { get; set; }

    // System fields
    public DateTime DateAdded { get; set; }
    public DateTime? DateModified { get; set; }
}

public class MovieArtists
{
    public List<string> Actors { get; set; } = new();
    public List<string> Directors { get; set; } = new();
    public List<string> Writers { get; set; } = new();
}
```

### EF Core Configuration

```csharp
namespace Hardcopy.Infrastructure.Data.Configurations;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("Movies");

        builder.HasKey(m => m.Id);

        // Core columns
        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(m => m.Description)
            .HasMaxLength(4000);

        builder.Property(m => m.ImageUrl)
            .HasMaxLength(2048);

        // JSON columns
        builder.OwnsOne(m => m.Artists, a => a.ToJson());

        builder.Property(m => m.Genre)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new()
            );

        builder.Property(m => m.AdditionalDetails)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, (JsonSerializerOptions?)null)
            );

        // Indexes
        builder.HasIndex(m => m.OwnerId);
        builder.HasIndex(m => m.Title);
        builder.HasIndex(m => m.ReleaseYear);
    }
}
```

## JSON Column Structures

### Artists

```json
{
  "actors": ["Keanu Reeves", "Laurence Fishburne", "Carrie-Anne Moss"],
  "directors": ["Lana Wachowski", "Lilly Wachowski"],
  "writers": ["Lilly Wachowski", "Lana Wachowski"]
}
```

**Constraints**:
- Each name: max 200 characters
- Arrays can be empty

### Genre

```json
["Action", "Sci-Fi"]
```

**Constraints**:
- Each genre: max 50 characters
- Array can be empty

### AdditionalDetails

```json
{
  "imdbID": "tt0133093",
  "Rated": "R",
  "Released": "31 Mar 1999",
  "Awards": "Won 4 Oscars. 42 wins & 52 nominations total",
  "BoxOffice": "$177,559,005",
  "Language": "English",
  "Country": "United States, Australia",
  "Metascore": "73",
  "imdbRating": "8.7",
  "Ratings": [
    {"Source": "Internet Movie Database", "Value": "8.7/10"},
    {"Source": "Rotten Tomatoes", "Value": "83%"}
  ]
}
```

**Constraints**:
- Flexible schema - stores any OMDB fields
- No explicit validation on individual fields

## DTOs

### MovieDto (full details)

```csharp
public record MovieDto(
    Guid Id,
    string Title,
    int? ReleaseYear,
    int? Runtime,
    string? ImageUrl,
    string? Description,
    MovieArtistsDto? Artists,
    List<string> Genre,
    Dictionary<string, object>? AdditionalDetails,
    DateTime DateAdded
);

public record MovieArtistsDto(
    List<string> Actors,
    List<string> Directors,
    List<string> Writers
);
```

### MovieListItemDto (list view)

```csharp
public record MovieListItemDto(
    Guid Id,
    string Title,
    int? ReleaseYear,
    string? ImageUrl
);
```

### CreateMovieRequest

```csharp
public record CreateMovieRequest(
    string Title,
    int? ReleaseYear,
    int? Runtime,
    string? ImageUrl,
    string? Description,
    MovieArtistsDto? Artists,
    List<string>? Genre,
    Dictionary<string, object>? AdditionalDetails
);
```

### UpdateMovieRequest

```csharp
public record UpdateMovieRequest(
    string Title,
    int? ReleaseYear,
    int? Runtime,
    string? ImageUrl,
    string? Description,
    MovieArtistsDto? Artists,
    List<string>? Genre,
    Dictionary<string, object>? AdditionalDetails
);
```

### MovieFilterParams

```csharp
public record MovieFilterParams(
    string? TitleSearch,
    int? YearFrom,
    int? YearTo,
    int? RuntimeLessThan,
    int? RuntimeGreaterThan,
    List<string>? Genres,
    List<string>? Artists,
    int Page = 1,
    int PageSize = 20
);
```

## Validation Rules

| Field | Rule | Error Message |
|-------|------|---------------|
| Title | Required, 1-500 chars | "Title is required and must be 500 characters or less" |
| Description | Max 4000 chars | "Description must be 4000 characters or less" |
| ImageUrl | Max 2048 chars, valid URL format | "Image URL must be a valid URL and 2048 characters or less" |
| Artist names | Max 200 chars each | "Artist name must be 200 characters or less" |
| Genre names | Max 50 chars each | "Genre must be 50 characters or less" |
| ReleaseYear | If provided, must be > 1800 | "Release year must be after 1800" |
| Runtime | If provided, must be > 0 | "Runtime must be a positive number" |

## State Transitions

Movie entity has no explicit state machine. Operations:

```
[Created] → Add → [Exists]
[Exists] → Edit → [Exists] (DateModified updated)
[Exists] → Delete → [Removed]
```

## Future Extensibility

The data model supports future media types through:

1. **JSON Artists column**: Books use `{authors: []}`, Music uses `{artists: [], composers: []}`
2. **JSON AdditionalDetails**: Flexible schema for media-specific metadata
3. **Potential base MediaItem table**: Could refactor Movie to inherit from MediaItem if polymorphic queries needed
