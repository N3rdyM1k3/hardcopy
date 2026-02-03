# Tasks: Movie Collection Management

**Input**: Design documents from `/specs/001-movie-collection/`
**Prerequisites**: plan.md, spec.md, data-model.md, contracts/openapi.yaml, research.md, quickstart.md

**Tests**: Included per constitution (TDD mandatory). Backend: xUnit. Frontend: Jest.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3, US4)
- Include exact file paths in descriptions

## Path Conventions

- **Backend**: `src/Hardcopy.{Domain|Application|Infrastructure|Api}/`
- **Backend Tests**: `tests/Hardcopy.{Domain|Application|Infrastructure|Api}.Tests/`
- **Frontend**: `frontend/src/`
- **Frontend Tests**: `frontend/src/__tests__/` or colocated `*.test.tsx`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [ ] T001 Create .NET solution with Clean Architecture projects per quickstart.md in `Hardcopy.sln`
- [ ] T002 Add project references (Domain←Application←Infrastructure, Application+Infrastructure←Api)
- [ ] T003 [P] Add NuGet packages: EF Core, Swashbuckle, Serilog to appropriate projects
- [ ] T004 [P] Add test project NuGet packages: xUnit, Moq, FluentAssertions, EF InMemory to test projects
- [ ] T005 [P] Create React frontend with TypeScript template in `frontend/`
- [ ] T006 [P] Add frontend dependencies: @tanstack/react-query, axios in `frontend/package.json`
- [ ] T007 [P] Add frontend test dependencies: @testing-library/react, @testing-library/jest-dom, msw in `frontend/package.json`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

### Domain Layer

- [ ] T008 [P] Create Movie entity in `src/Hardcopy.Domain/Entities/Movie.cs`
- [ ] T009 [P] Create MovieArtists value object in `src/Hardcopy.Domain/Entities/MovieArtists.cs`

### Application Layer

- [ ] T010 [P] Create IMovieRepository interface in `src/Hardcopy.Application/Interfaces/IMovieRepository.cs`
- [ ] T011 [P] Create MovieDto in `src/Hardcopy.Application/Movies/DTOs/MovieDto.cs`
- [ ] T012 [P] Create MovieListItemDto in `src/Hardcopy.Application/Movies/DTOs/MovieListItemDto.cs`
- [ ] T013 [P] Create MovieArtistsDto in `src/Hardcopy.Application/Movies/DTOs/MovieArtistsDto.cs`
- [ ] T014 [P] Create PagedResult generic class in `src/Hardcopy.Application/Common/PagedResult.cs`
- [ ] T015 Create IMovieService interface in `src/Hardcopy.Application/Interfaces/IMovieService.cs`

### Infrastructure Layer

- [ ] T016 Create HardcopyDbContext in `src/Hardcopy.Infrastructure/Data/HardcopyDbContext.cs`
- [ ] T017 Create MovieConfiguration (EF Core) with JSON columns in `src/Hardcopy.Infrastructure/Data/Configurations/MovieConfiguration.cs`
- [ ] T018 Create initial EF Core migration for Movies table
- [ ] T019 Create MovieRepository implementing IMovieRepository in `src/Hardcopy.Infrastructure/Repositories/MovieRepository.cs`

### API Layer

- [ ] T020 Configure Program.cs with DI, Swagger, Serilog, CORS in `src/Hardcopy.Api/Program.cs`
- [ ] T021 [P] Configure appsettings.json with connection string in `src/Hardcopy.Api/appsettings.json`
- [ ] T022 [P] Configure appsettings.Development.json for LocalDB in `src/Hardcopy.Api/appsettings.Development.json`

### Frontend Foundation

- [ ] T023 [P] Create Movie TypeScript types in `frontend/src/types/movie.ts`
- [ ] T024 [P] Create API client base setup in `frontend/src/services/movieApi.ts`
- [ ] T025 Configure React Query provider in `frontend/src/App.tsx`
- [ ] T026 [P] Setup MSW (Mock Service Worker) for API mocking in `frontend/src/mocks/handlers.ts`

### Foundation Tests

- [ ] T027 [P] Create test helper for in-memory DbContext in `tests/Hardcopy.Infrastructure.Tests/TestDbContextFactory.cs`
- [ ] T028 [P] Create WebApplicationFactory for API integration tests in `tests/Hardcopy.Api.Tests/CustomWebApplicationFactory.cs`

**Checkpoint**: Foundation ready - user story implementation can now begin

---

## Phase 3: User Story 1 - Add Movie to Collection (Priority: P1) 🎯 MVP

**Goal**: Users can add a movie to their collection with title (required) and optional metadata

**Independent Test**: Add a movie with just a title and verify it appears in the collection

### Tests for User Story 1 ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T029 [P] [US1] Unit test for CreateMovieValidator in `tests/Hardcopy.Application.Tests/Movies/Validators/CreateMovieValidatorTests.cs`
- [ ] T030 [P] [US1] Unit test for MovieService.CreateAsync in `tests/Hardcopy.Application.Tests/Movies/MovieServiceCreateTests.cs`
- [ ] T031 [P] [US1] Integration test for MovieRepository.CreateAsync in `tests/Hardcopy.Infrastructure.Tests/Repositories/MovieRepositoryCreateTests.cs`
- [ ] T032 [P] [US1] API integration test for POST /movies in `tests/Hardcopy.Api.Tests/Controllers/MoviesControllerCreateTests.cs`
- [ ] T033 [P] [US1] Jest test for MovieForm component in `frontend/src/components/__tests__/MovieForm.test.tsx`

### Backend Implementation for User Story 1

- [ ] T034 [US1] Create CreateMovieRequest DTO in `src/Hardcopy.Application/Movies/DTOs/CreateMovieRequest.cs`
- [ ] T035 [US1] Create CreateMovieValidator with FluentValidation in `src/Hardcopy.Application/Movies/Validators/CreateMovieValidator.cs`
- [ ] T036 [US1] Implement MovieService.CreateAsync in `src/Hardcopy.Application/Movies/MovieService.cs`
- [ ] T037 [US1] Add CreateAsync to MovieRepository in `src/Hardcopy.Infrastructure/Repositories/MovieRepository.cs`
- [ ] T038 [US1] Create POST /api/v1/movies endpoint in `src/Hardcopy.Api/Controllers/MoviesController.cs`
- [ ] T039 [US1] Add Serilog logging for movie creation operations

### Frontend Implementation for User Story 1

- [ ] T040 [US1] Create MovieForm component in `frontend/src/components/MovieForm.tsx`
- [ ] T041 [US1] Create useCreateMovie hook in `frontend/src/hooks/useMovies.ts`
- [ ] T042 [US1] Add createMovie function to movieApi service in `frontend/src/services/movieApi.ts`
- [ ] T043 [US1] Integrate MovieForm into CollectionPage in `frontend/src/pages/CollectionPage.tsx`

**Checkpoint**: User Story 1 complete - users can add movies to their collection

---

## Phase 4: User Story 2 - View and Filter Movie Collection (Priority: P2)

**Goal**: Users can browse their collection with filtering by title, year, runtime, genre, and artists

**Independent Test**: View collection with multiple movies and apply filters to verify correct results

### Tests for User Story 2 ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T044 [P] [US2] Unit test for MovieService.GetAllAsync filtering logic in `tests/Hardcopy.Application.Tests/Movies/MovieServiceGetAllTests.cs`
- [ ] T045 [P] [US2] Unit test for MovieService.GetByIdAsync in `tests/Hardcopy.Application.Tests/Movies/MovieServiceGetByIdTests.cs`
- [ ] T046 [P] [US2] Integration test for MovieRepository filtering with JSON columns in `tests/Hardcopy.Infrastructure.Tests/Repositories/MovieRepositoryFilterTests.cs`
- [ ] T047 [P] [US2] API integration test for GET /movies with filters in `tests/Hardcopy.Api.Tests/Controllers/MoviesControllerGetAllTests.cs`
- [ ] T048 [P] [US2] API integration test for GET /movies/{id} in `tests/Hardcopy.Api.Tests/Controllers/MoviesControllerGetByIdTests.cs`
- [ ] T049 [P] [US2] Jest test for MovieList component in `frontend/src/components/__tests__/MovieList.test.tsx`
- [ ] T050 [P] [US2] Jest test for FilterPanel component in `frontend/src/components/__tests__/FilterPanel.test.tsx`
- [ ] T051 [P] [US2] Jest test for EmptyState component in `frontend/src/components/__tests__/EmptyState.test.tsx`

### Backend Implementation for User Story 2

- [ ] T052 [US2] Create MovieFilterParams DTO in `src/Hardcopy.Application/Movies/DTOs/MovieFilterParams.cs`
- [ ] T053 [US2] Implement MovieService.GetAllAsync with filtering in `src/Hardcopy.Application/Movies/MovieService.cs`
- [ ] T054 [US2] Add GetAllAsync with JSON column filtering to MovieRepository in `src/Hardcopy.Infrastructure/Repositories/MovieRepository.cs`
- [ ] T055 [US2] Implement MovieService.GetByIdAsync in `src/Hardcopy.Application/Movies/MovieService.cs`
- [ ] T056 [US2] Add GetByIdAsync to MovieRepository in `src/Hardcopy.Infrastructure/Repositories/MovieRepository.cs`
- [ ] T057 [US2] Create GET /api/v1/movies endpoint with query params in `src/Hardcopy.Api/Controllers/MoviesController.cs`
- [ ] T058 [US2] Create GET /api/v1/movies/{id} endpoint in `src/Hardcopy.Api/Controllers/MoviesController.cs`
- [ ] T059 [US2] Add Serilog logging for movie retrieval and filtering operations

### Frontend Implementation for User Story 2

- [ ] T060 [P] [US2] Create MovieCard component in `frontend/src/components/MovieCard.tsx`
- [ ] T061 [P] [US2] Create MovieList component in `frontend/src/components/MovieList.tsx`
- [ ] T062 [P] [US2] Create EmptyState component in `frontend/src/components/EmptyState.tsx`
- [ ] T063 [P] [US2] Create FilterPanel component in `frontend/src/components/FilterPanel.tsx`
- [ ] T064 [US2] Create MovieDetail component in `frontend/src/components/MovieDetail.tsx`
- [ ] T065 [US2] Create useMovies hook with filtering in `frontend/src/hooks/useMovies.ts`
- [ ] T066 [US2] Add getMovies and getMovie functions to movieApi in `frontend/src/services/movieApi.ts`
- [ ] T067 [US2] Create MovieDetailPage in `frontend/src/pages/MovieDetailPage.tsx`
- [ ] T068 [US2] Integrate MovieList, FilterPanel, EmptyState into CollectionPage in `frontend/src/pages/CollectionPage.tsx`
- [ ] T069 [US2] Add React Router for navigation between collection and detail views

**Checkpoint**: User Stories 1 AND 2 complete - users can add and browse/filter their collection

---

## Phase 5: User Story 3 - Edit Movie Details (Priority: P3)

**Goal**: Users can edit any field of movies they've added

**Independent Test**: Edit a movie's title and verify the change persists

### Tests for User Story 3 ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T070 [P] [US3] Unit test for UpdateMovieValidator in `tests/Hardcopy.Application.Tests/Movies/Validators/UpdateMovieValidatorTests.cs`
- [ ] T071 [P] [US3] Unit test for MovieService.UpdateAsync in `tests/Hardcopy.Application.Tests/Movies/MovieServiceUpdateTests.cs`
- [ ] T072 [P] [US3] Integration test for MovieRepository.UpdateAsync in `tests/Hardcopy.Infrastructure.Tests/Repositories/MovieRepositoryUpdateTests.cs`
- [ ] T073 [P] [US3] API integration test for PUT /movies/{id} in `tests/Hardcopy.Api.Tests/Controllers/MoviesControllerUpdateTests.cs`
- [ ] T074 [P] [US3] Jest test for MovieForm edit mode in `frontend/src/components/__tests__/MovieForm.edit.test.tsx`

### Backend Implementation for User Story 3

- [ ] T075 [US3] Create UpdateMovieRequest DTO in `src/Hardcopy.Application/Movies/DTOs/UpdateMovieRequest.cs`
- [ ] T076 [US3] Create UpdateMovieValidator in `src/Hardcopy.Application/Movies/Validators/UpdateMovieValidator.cs`
- [ ] T077 [US3] Implement MovieService.UpdateAsync in `src/Hardcopy.Application/Movies/MovieService.cs`
- [ ] T078 [US3] Add UpdateAsync to MovieRepository in `src/Hardcopy.Infrastructure/Repositories/MovieRepository.cs`
- [ ] T079 [US3] Create PUT /api/v1/movies/{id} endpoint in `src/Hardcopy.Api/Controllers/MoviesController.cs`
- [ ] T080 [US3] Add Serilog logging for movie update operations

### Frontend Implementation for User Story 3

- [ ] T081 [US3] Create useUpdateMovie hook in `frontend/src/hooks/useMovies.ts`
- [ ] T082 [US3] Add updateMovie function to movieApi in `frontend/src/services/movieApi.ts`
- [ ] T083 [US3] Add edit mode to MovieForm component in `frontend/src/components/MovieForm.tsx`
- [ ] T084 [US3] Integrate edit functionality into MovieDetailPage in `frontend/src/pages/MovieDetailPage.tsx`

**Checkpoint**: User Stories 1, 2, AND 3 complete - full add/view/edit functionality

---

## Phase 6: User Story 4 - Remove Movie from Collection (Priority: P4)

**Goal**: Users can delete movies with confirmation

**Independent Test**: Remove a movie and verify it no longer appears in the collection

### Tests for User Story 4 ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T085 [P] [US4] Unit test for MovieService.DeleteAsync in `tests/Hardcopy.Application.Tests/Movies/MovieServiceDeleteTests.cs`
- [ ] T086 [P] [US4] Integration test for MovieRepository.DeleteAsync in `tests/Hardcopy.Infrastructure.Tests/Repositories/MovieRepositoryDeleteTests.cs`
- [ ] T087 [P] [US4] API integration test for DELETE /movies/{id} in `tests/Hardcopy.Api.Tests/Controllers/MoviesControllerDeleteTests.cs`
- [ ] T088 [P] [US4] Jest test for DeleteConfirmation component in `frontend/src/components/__tests__/DeleteConfirmation.test.tsx`

### Backend Implementation for User Story 4

- [ ] T089 [US4] Implement MovieService.DeleteAsync in `src/Hardcopy.Application/Movies/MovieService.cs`
- [ ] T090 [US4] Add DeleteAsync to MovieRepository in `src/Hardcopy.Infrastructure/Repositories/MovieRepository.cs`
- [ ] T091 [US4] Create DELETE /api/v1/movies/{id} endpoint in `src/Hardcopy.Api/Controllers/MoviesController.cs`
- [ ] T092 [US4] Add Serilog logging for movie deletion operations

### Frontend Implementation for User Story 4

- [ ] T093 [US4] Create DeleteConfirmation component in `frontend/src/components/DeleteConfirmation.tsx`
- [ ] T094 [US4] Create useDeleteMovie hook in `frontend/src/hooks/useMovies.ts`
- [ ] T095 [US4] Add deleteMovie function to movieApi in `frontend/src/services/movieApi.ts`
- [ ] T096 [US4] Integrate delete with confirmation into MovieDetailPage in `frontend/src/pages/MovieDetailPage.tsx`

**Checkpoint**: All user stories complete - full CRUD functionality

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [ ] T097 [P] Add global error handling middleware in `src/Hardcopy.Api/Middleware/ErrorHandlingMiddleware.cs`
- [ ] T098 [P] Add correlation ID middleware for request tracing in `src/Hardcopy.Api/Middleware/CorrelationIdMiddleware.cs`
- [ ] T099 [P] Create frontend error boundary component in `frontend/src/components/ErrorBoundary.tsx`
- [ ] T100 Run all backend tests and verify passing: `dotnet test`
- [ ] T101 Run all frontend tests and verify passing: `npm test`
- [ ] T102 Validate all acceptance scenarios from spec.md manually
- [ ] T103 Run quickstart.md setup steps to verify documentation accuracy

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Story 1 (Phase 3)**: Depends on Foundational - MVP
- **User Story 2 (Phase 4)**: Depends on Foundational (builds on US1 components)
- **User Story 3 (Phase 5)**: Depends on Foundational (uses US1/US2 components)
- **User Story 4 (Phase 6)**: Depends on Foundational (uses US2 detail view)
- **Polish (Phase 7)**: Depends on all user stories being complete

### User Story Dependencies

- **US1 (P1)**: No story dependencies - delivers MVP value independently
- **US2 (P2)**: No story dependencies - uses same Movie entity
- **US3 (P3)**: Logically uses US2 detail view for UX, but backend is independent
- **US4 (P4)**: Logically uses US2 detail view for UX, but backend is independent

### Within Each User Story (TDD Flow)

1. **Tests FIRST** - Write all tests, verify they FAIL
2. DTOs/Validators second
3. Service methods third
4. Repository methods fourth
5. API endpoints fifth
6. Frontend components/hooks last
7. **Verify tests PASS**

### Parallel Opportunities

- **Phase 1**: T003-T007 can run in parallel
- **Phase 2**: T008-T009 (Domain), T010-T015 (Application), T021-T022 (configs), T023-T024, T026-T028 can run in parallel
- **Phase 3 Tests**: T029-T033 can run in parallel
- **Phase 4 Tests**: T044-T051 can run in parallel
- **Phase 4 Frontend**: T060-T063 can run in parallel
- **Phase 5 Tests**: T070-T074 can run in parallel
- **Phase 6 Tests**: T085-T088 can run in parallel
- **Phase 7**: T097-T099 can run in parallel

---

## Parallel Example: User Story 1 Tests

```bash
# Launch all US1 tests in parallel (write tests FIRST):
Task: "Unit test for CreateMovieValidator in tests/Hardcopy.Application.Tests/Movies/Validators/CreateMovieValidatorTests.cs"
Task: "Unit test for MovieService.CreateAsync in tests/Hardcopy.Application.Tests/Movies/MovieServiceCreateTests.cs"
Task: "Integration test for MovieRepository.CreateAsync in tests/Hardcopy.Infrastructure.Tests/Repositories/MovieRepositoryCreateTests.cs"
Task: "API integration test for POST /movies in tests/Hardcopy.Api.Tests/Controllers/MoviesControllerCreateTests.cs"
Task: "Jest test for MovieForm component in frontend/src/components/__tests__/MovieForm.test.tsx"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1 (tests first, then implementation)
4. **STOP and VALIDATE**: Run tests, verify all pass
5. Deploy/demo if ready

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready
2. Add User Story 1 (TDD) → All tests pass → MVP!
3. Add User Story 2 (TDD) → All tests pass → Browse/filter works
4. Add User Story 3 (TDD) → All tests pass → Edit works
5. Add User Story 4 (TDD) → All tests pass → Full CRUD
6. Polish → Production ready

### Test Commands

```bash
# Run all backend tests
dotnet test

# Run specific test project
dotnet test tests/Hardcopy.Application.Tests

# Run frontend tests
cd frontend && npm test

# Run frontend tests with coverage
cd frontend && npm test -- --coverage
```

### Suggested Commits

- After Phase 1: `chore: initialize solution structure`
- After Phase 2: `feat: add foundational infrastructure`
- After Phase 3 tests: `test: add US1 create movie tests (red)`
- After Phase 3 impl: `feat: add movie creation (US1) - tests pass`
- After Phase 4 tests: `test: add US2 view/filter tests (red)`
- After Phase 4 impl: `feat: add collection browsing and filtering (US2) - tests pass`
- After Phase 5 tests: `test: add US3 edit tests (red)`
- After Phase 5 impl: `feat: add movie editing (US3) - tests pass`
- After Phase 6 tests: `test: add US4 delete tests (red)`
- After Phase 6 impl: `feat: add movie deletion (US4) - tests pass`
- After Phase 7: `chore: add error handling and polish`

---

## Notes

- [P] tasks = different files, no dependencies on incomplete tasks
- [Story] label maps task to specific user story for traceability
- Each user story should be independently completable and testable
- **TDD is mandatory**: Write tests first, verify they fail, then implement
- Commit after each task or logical group
- Stop at any checkpoint to validate story independently
- Authentication is stubbed (hardcoded user ID) until auth feature is implemented
