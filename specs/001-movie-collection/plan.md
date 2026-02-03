# Implementation Plan: Movie Collection Management

**Branch**: `001-movie-collection` | **Date**: 2026-01-31 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-movie-collection/spec.md`

## Summary

Implement CRUD operations for managing a personal movie collection with filtering capabilities. Users can add, view, edit, and delete movies with metadata including title, year, runtime, genres, artists, and description. Filtering supports title search, year range, runtime range, and multi-select for genres and artists.

**Technical Approach**: Clean Architecture backend (.NET 9 / EF Core / SQL Server) with React frontend. Movie entity uses SQL columns for frequently filtered fields and JSON columns for flexible metadata (artists, genres, additional details).

## Technical Context

**Language/Version**: C# / .NET 9, TypeScript / React
**Primary Dependencies**: ASP.NET Core, Entity Framework Core, Swashbuckle (Swagger), Serilog, React
**Storage**: SQL Server with JSON columns (Artists, Genre, AdditionalDetails)
**Testing**: xUnit (backend), Jest (frontend)
**Target Platform**: Web application (Azure hosting)
**Project Type**: Web application (frontend + backend)
**Performance Goals**: Support 1,000+ movies per user with sub-second filter response
**Constraints**: JSON column queries acceptable for expected collection sizes (low 1000s max)
**Scale/Scope**: Single-user focus initially; data isolated per user

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Status | Notes |
|-----------|--------|-------|
| I. Clean Architecture | ✅ PASS | Domain/Application/Infrastructure/API layers planned |
| II. API-First Design | ✅ PASS | REST API with /api/v1/ prefix, Swagger docs |
| III. Test-Driven Development | ✅ PASS | xUnit + Jest specified |
| IV. Structured Observability | ✅ PASS | Serilog with correlation IDs planned |
| V. Secure by Default | ✅ PASS | User data isolation, input validation at API boundary |
| VI. Iterative Development | ✅ PASS | User stories prioritized P1-P4 for incremental delivery |
| VII. Future-Ready Design | ✅ PASS | JSON columns for flexible metadata, multi-media ready |

## Project Structure

### Documentation (this feature)

```text
specs/001-movie-collection/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output (OpenAPI spec)
└── tasks.md             # Phase 2 output (/speckit.tasks command)
```

### Source Code (repository root)

```text
src/
├── Hardcopy.Domain/
│   └── Entities/
│       └── Movie.cs
├── Hardcopy.Application/
│   ├── Movies/
│   │   ├── Commands/
│   │   │   ├── CreateMovie.cs
│   │   │   ├── UpdateMovie.cs
│   │   │   └── DeleteMovie.cs
│   │   ├── Queries/
│   │   │   ├── GetMovie.cs
│   │   │   ├── GetMovies.cs
│   │   │   └── MovieFilterParams.cs
│   │   └── DTOs/
│   │       ├── MovieDto.cs
│   │       ├── MovieListItemDto.cs
│   │       └── CreateMovieRequest.cs
│   └── Interfaces/
│       └── IMovieRepository.cs
├── Hardcopy.Infrastructure/
│   ├── Data/
│   │   ├── HardcopyDbContext.cs
│   │   └── Configurations/
│   │       └── MovieConfiguration.cs
│   └── Repositories/
│       └── MovieRepository.cs
└── Hardcopy.Api/
    ├── Controllers/
    │   └── MoviesController.cs
    ├── Program.cs
    └── appsettings.json

tests/
├── Hardcopy.Domain.Tests/
├── Hardcopy.Application.Tests/
│   └── Movies/
├── Hardcopy.Infrastructure.Tests/
│   └── Repositories/
└── Hardcopy.Api.Tests/
    └── Controllers/

frontend/
├── src/
│   ├── components/
│   │   ├── MovieCard.tsx
│   │   ├── MovieList.tsx
│   │   ├── MovieDetail.tsx
│   │   ├── MovieForm.tsx
│   │   ├── FilterPanel.tsx
│   │   └── EmptyState.tsx
│   ├── pages/
│   │   ├── CollectionPage.tsx
│   │   └── MovieDetailPage.tsx
│   ├── services/
│   │   └── movieApi.ts
│   ├── hooks/
│   │   └── useMovies.ts
│   └── types/
│       └── movie.ts
└── tests/
    └── components/
```

**Structure Decision**: Web application structure with Clean Architecture backend (4 projects) and React frontend. Aligns with constitution's Code Organization guidelines.

## Complexity Tracking

> No violations - all gates pass.

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| N/A | N/A | N/A |
