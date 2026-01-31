# Research: Movie Collection Management

**Feature**: 001-movie-collection
**Date**: 2026-01-31

## Research Topics

### 1. SQL Server JSON Column Queries in EF Core

**Decision**: Use `nvarchar(max)` columns with EF Core's JSON support for Artists, Genre, and AdditionalDetails.

**Rationale**:
- EF Core 7+ supports JSON columns natively with `ToJson()` configuration
- SQL Server 2016+ supports `JSON_VALUE`, `JSON_QUERY`, `OPENJSON` for querying
- For filtering within JSON arrays (genres, artists), use `OPENJSON` with `CROSS APPLY`
- Performance acceptable for collections up to low thousands (per spec assumptions)

**Implementation Pattern**:
```csharp
// Entity configuration
modelBuilder.Entity<Movie>()
    .OwnsOne(m => m.Artists, a => a.ToJson());

// Filtering by genre (SQL Server)
// WHERE EXISTS (SELECT 1 FROM OPENJSON(Genre) WHERE value = @genre)
```

**Alternatives Considered**:
- Separate normalized tables for Artists/Genres: Rejected - adds complexity, schema changes for new media types
- PostgreSQL with native JSON: Rejected - SQL Server mandated by constitution

---

### 2. Clean Architecture Service Pattern (without MediatR)

**Decision**: Use traditional service classes in the Application layer instead of MediatR handlers.

**Rationale**:
- Simpler mental model for small team/project
- Direct service injection is easier to debug and navigate
- Can migrate to MediatR later if complexity warrants it
- Constitution allows flexibility here

**Implementation Pattern**:
```csharp
// Application layer service
public class MovieService : IMovieService
{
    private readonly IMovieRepository _repository;

    public async Task<MovieDto> CreateAsync(CreateMovieRequest request);
    public async Task<MovieDto> GetByIdAsync(Guid id, Guid userId);
    public async Task<PagedResult<MovieListItemDto>> GetAllAsync(MovieFilterParams filter, Guid userId);
    public async Task UpdateAsync(Guid id, UpdateMovieRequest request, Guid userId);
    public async Task DeleteAsync(Guid id, Guid userId);
}
```

**Alternatives Considered**:
- MediatR with CQRS: Rejected for now - adds ceremony without clear benefit at current scale

---

### 3. Filtering Strategy with OR/AND Logic

**Decision**: Build dynamic LINQ queries with composable filter predicates.

**Rationale**:
- EF Core translates LINQ to efficient SQL
- Composable approach allows adding filters incrementally
- OR logic within filter types, AND across filter types matches spec

**Implementation Pattern**:
```csharp
public class MovieFilterParams
{
    public string? TitleSearch { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public int? RuntimeLessThan { get; set; }
    public int? RuntimeGreaterThan { get; set; }
    public List<string>? Genres { get; set; }      // OR'd
    public List<string>? Artists { get; set; }     // OR'd
}

// Query composition
IQueryable<Movie> query = _context.Movies.Where(m => m.OwnerId == userId);

if (!string.IsNullOrEmpty(filter.TitleSearch))
    query = query.Where(m => m.Title.Contains(filter.TitleSearch));

if (filter.Genres?.Any() == true)
    query = query.Where(m => filter.Genres.Any(g => m.Genre.Contains(g)));
```

**Alternatives Considered**:
- Specification pattern: Overkill for current filter complexity
- Raw SQL: Loses type safety and EF tracking benefits

---

### 4. User Data Isolation Pattern

**Decision**: Filter by `OwnerId` at the repository/service level; never expose cross-user data.

**Rationale**:
- Simple and effective for single-tenant-per-user model
- UserId comes from authenticated claims (stubbed until auth feature)
- All queries include `WHERE OwnerId = @userId`

**Implementation Pattern**:
```csharp
// All repository methods require userId parameter
public interface IMovieRepository
{
    Task<Movie?> GetByIdAsync(Guid id, Guid userId);
    Task<IEnumerable<Movie>> GetAllAsync(MovieFilterParams filter, Guid userId);
    // userId always filters results
}
```

**Alternatives Considered**:
- Global query filters in EF Core: Requires careful handling of current user context
- Row-level security in SQL Server: More complex, better for multi-tenant SaaS

---

### 5. React Frontend State Management

**Decision**: React Query (TanStack Query) for server state; React Context for minimal UI state.

**Rationale**:
- React Query handles caching, refetching, pagination naturally
- No need for Redux complexity for this feature scope
- Filters can be managed as URL query parameters for shareability
- Constitution leaves React specifics TBD - this is a reasonable default

**Implementation Pattern**:
```typescript
// Custom hook with React Query
export function useMovies(filters: MovieFilters) {
  return useQuery({
    queryKey: ['movies', filters],
    queryFn: () => movieApi.getMovies(filters),
  });
}

// Mutations
export function useCreateMovie() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: movieApi.createMovie,
    onSuccess: () => queryClient.invalidateQueries(['movies']),
  });
}
```

**Alternatives Considered**:
- Redux + RTK Query: Heavier, warranted for larger apps
- Zustand: Good alternative, but React Query covers server state needs

---

### 6. API Pagination Strategy

**Decision**: Offset-based pagination with configurable page size.

**Rationale**:
- Simple to implement with EF Core `.Skip()` and `.Take()`
- Adequate for expected collection sizes (1000s)
- Front-end can show page numbers easily

**Implementation Pattern**:
```csharp
public class PagedResult<T>
{
    public List<T> Items { get; set; }
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

// API: GET /api/v1/movies?page=1&pageSize=20&titleSearch=matrix
```

**Alternatives Considered**:
- Cursor-based pagination: Better for infinite scroll, but offset is simpler and sufficient
- No pagination: Not viable for large collections

---

## Summary

| Topic | Decision | Confidence |
|-------|----------|------------|
| JSON Columns | EF Core ToJson() with SQL Server OPENJSON for queries | High |
| Service Pattern | Traditional services (no MediatR) | High |
| Filtering | Composable LINQ predicates | High |
| Data Isolation | OwnerId filter on all queries | High |
| Frontend State | React Query + Context | Medium (can adjust) |
| Pagination | Offset-based | High |

All NEEDS CLARIFICATION items resolved. Ready for Phase 1 design.
