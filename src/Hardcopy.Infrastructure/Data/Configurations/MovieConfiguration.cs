using Hardcopy.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Hardcopy.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core configuration for the Movie entity.
/// </summary>
public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("Movies");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.Property(m => m.OwnerId)
            .IsRequired();

        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(m => m.ReleaseYear);

        builder.Property(m => m.Runtime);

        builder.Property(m => m.ImageUrl)
            .HasMaxLength(2048);

        builder.Property(m => m.Description)
            .HasMaxLength(4000);

        builder.Property(m => m.DateAdded)
            .IsRequired();

        builder.Property(m => m.DateModified);

        // JSON column for Artists - using value converter for compatibility with InMemory provider
        builder.Property(m => m.Artists)
            .HasConversion(
                v => v == null ? null : JsonSerializer.Serialize(v, JsonOptions),
                v => v == null ? null : JsonSerializer.Deserialize<MovieArtists>(v, JsonOptions))
            .HasColumnType("nvarchar(max)");

        // JSON column for Genre array
        builder.Property(m => m.Genre)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<List<string>>(v, JsonOptions) ?? new List<string>())
            .Metadata.SetValueComparer(new ValueComparer<List<string>>(
                (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList()));

        builder.Property(m => m.Genre)
            .HasColumnType("nvarchar(max)");

        // JSON column for AdditionalDetails
        builder.Property(m => m.AdditionalDetails)
            .HasConversion(
                v => v == null ? null : JsonSerializer.Serialize(v, JsonOptions),
                v => v == null ? null : JsonSerializer.Deserialize<Dictionary<string, object>>(v, JsonOptions))
            .HasColumnType("nvarchar(max)");

        // Indexes
        builder.HasIndex(m => m.OwnerId);
        builder.HasIndex(m => new { m.OwnerId, m.Title });
        builder.HasIndex(m => new { m.OwnerId, m.ReleaseYear });
        builder.HasIndex(m => new { m.OwnerId, m.DateAdded });
    }
}
