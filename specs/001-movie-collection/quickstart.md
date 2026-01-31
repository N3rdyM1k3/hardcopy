# Quickstart: Movie Collection Management

**Feature**: 001-movie-collection
**Date**: 2026-01-31

## Prerequisites

- .NET 9 SDK
- Node.js 18+ and npm
- SQL Server (LocalDB for development)
- IDE: Visual Studio 2022+ or VS Code with C# extension

## Backend Setup

### 1. Create Solution Structure

```bash
# From repository root
dotnet new sln -n Hardcopy

# Create projects
dotnet new classlib -n Hardcopy.Domain -o src/Hardcopy.Domain
dotnet new classlib -n Hardcopy.Application -o src/Hardcopy.Application
dotnet new classlib -n Hardcopy.Infrastructure -o src/Hardcopy.Infrastructure
dotnet new webapi -n Hardcopy.Api -o src/Hardcopy.Api

# Add to solution
dotnet sln add src/Hardcopy.Domain
dotnet sln add src/Hardcopy.Application
dotnet sln add src/Hardcopy.Infrastructure
dotnet sln add src/Hardcopy.Api

# Create test projects
dotnet new xunit -n Hardcopy.Domain.Tests -o tests/Hardcopy.Domain.Tests
dotnet new xunit -n Hardcopy.Application.Tests -o tests/Hardcopy.Application.Tests
dotnet new xunit -n Hardcopy.Infrastructure.Tests -o tests/Hardcopy.Infrastructure.Tests
dotnet new xunit -n Hardcopy.Api.Tests -o tests/Hardcopy.Api.Tests

dotnet sln add tests/Hardcopy.Domain.Tests
dotnet sln add tests/Hardcopy.Application.Tests
dotnet sln add tests/Hardcopy.Infrastructure.Tests
dotnet sln add tests/Hardcopy.Api.Tests
```

### 2. Add Project References

```bash
# Application depends on Domain
dotnet add src/Hardcopy.Application reference src/Hardcopy.Domain

# Infrastructure depends on Application
dotnet add src/Hardcopy.Infrastructure reference src/Hardcopy.Application

# API depends on Application and Infrastructure
dotnet add src/Hardcopy.Api reference src/Hardcopy.Application
dotnet add src/Hardcopy.Api reference src/Hardcopy.Infrastructure

# Test projects reference their targets
dotnet add tests/Hardcopy.Domain.Tests reference src/Hardcopy.Domain
dotnet add tests/Hardcopy.Application.Tests reference src/Hardcopy.Application
dotnet add tests/Hardcopy.Infrastructure.Tests reference src/Hardcopy.Infrastructure
dotnet add tests/Hardcopy.Api.Tests reference src/Hardcopy.Api
```

### 3. Add NuGet Packages

```bash
# Infrastructure - EF Core
dotnet add src/Hardcopy.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
dotnet add src/Hardcopy.Infrastructure package Microsoft.EntityFrameworkCore.Design

# API - Swagger, Serilog
dotnet add src/Hardcopy.Api package Swashbuckle.AspNetCore
dotnet add src/Hardcopy.Api package Serilog.AspNetCore
dotnet add src/Hardcopy.Api package Serilog.Sinks.Console

# Test projects
dotnet add tests/Hardcopy.Application.Tests package Moq
dotnet add tests/Hardcopy.Application.Tests package FluentAssertions
dotnet add tests/Hardcopy.Infrastructure.Tests package Microsoft.EntityFrameworkCore.InMemory
dotnet add tests/Hardcopy.Api.Tests package Microsoft.AspNetCore.Mvc.Testing
```

### 4. Configure Database

**appsettings.Development.json**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=Hardcopy;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### 5. Run Migrations

```bash
# From src/Hardcopy.Api
dotnet ef migrations add InitialCreate --project ../Hardcopy.Infrastructure
dotnet ef database update --project ../Hardcopy.Infrastructure
```

### 6. Run API

```bash
cd src/Hardcopy.Api
dotnet run
```

API available at: `https://localhost:5001/api/v1/movies`
Swagger UI at: `https://localhost:5001/swagger`

## Frontend Setup

### 1. Create React App

```bash
# From repository root
npx create-react-app frontend --template typescript
cd frontend
```

### 2. Add Dependencies

```bash
npm install @tanstack/react-query axios
npm install -D @types/node
```

### 3. Configure API Client

**src/services/movieApi.ts**:
```typescript
import axios from 'axios';

const api = axios.create({
  baseURL: '/api/v1',
});

export const movieApi = {
  getMovies: (params: MovieFilterParams) =>
    api.get<PagedMovieListResponse>('/movies', { params }),
  getMovie: (id: string) =>
    api.get<MovieDto>(`/movies/${id}`),
  createMovie: (data: CreateMovieRequest) =>
    api.post<MovieDto>('/movies', data),
  updateMovie: (id: string, data: UpdateMovieRequest) =>
    api.put<MovieDto>(`/movies/${id}`, data),
  deleteMovie: (id: string) =>
    api.delete(`/movies/${id}`),
};
```

### 4. Run Frontend

```bash
npm start
```

Frontend available at: `http://localhost:3000`

## Verify Setup

### API Health Check

```bash
curl https://localhost:5001/api/v1/movies
# Should return: {"items":[],"totalCount":0,"page":1,"pageSize":20,"totalPages":0}
```

### Create Test Movie

```bash
curl -X POST https://localhost:5001/api/v1/movies \
  -H "Content-Type: application/json" \
  -d '{"title":"The Matrix","releaseYear":1999}'
```

### Run Tests

```bash
# Backend
dotnet test

# Frontend
cd frontend && npm test
```

## Development Workflow

1. **Start backend**: `cd src/Hardcopy.Api && dotnet watch run`
2. **Start frontend**: `cd frontend && npm start`
3. **Run tests**: `dotnet test` / `npm test`

## Common Tasks

| Task | Command |
|------|---------|
| Add migration | `dotnet ef migrations add <Name> --project ../Hardcopy.Infrastructure` |
| Update database | `dotnet ef database update --project ../Hardcopy.Infrastructure` |
| Run all tests | `dotnet test` |
| Build release | `dotnet publish -c Release` |

## Troubleshooting

**Database connection fails**:
- Ensure LocalDB is installed: `sqllocaldb info`
- Start instance: `sqllocaldb start mssqllocaldb`

**CORS errors**:
- Verify CORS is configured in `Program.cs` for frontend origin

**Swagger not loading**:
- Check `/swagger/v1/swagger.json` for errors
- Ensure Swashbuckle is properly configured
