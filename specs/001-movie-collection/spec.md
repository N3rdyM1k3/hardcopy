# Feature Specification: Movie Collection Management

**Feature Branch**: `001-movie-collection`
**Created**: 2026-01-31
**Status**: Draft
**Input**: User description: "Movie collection CRUD - Add, view, edit, delete movies in your collection"

## Clarifications

### Session 2026-01-31

- Q: Which fields should be first-class SQL columns vs JSON columns, considering commonality across future media types? → A: SQL columns: Title, ReleaseYear, Runtime, ImageUrl, Description. JSON columns: Artists (actors/directors), Genre (multi-select array), AdditionalDetails (catch-all for other metadata). Format (physical media type) deprioritized.
- Q: How should user-specific fields (format, notes, purchase date) be handled? → A: Just track ownership for now. No user-specific fields beyond ownership.
- Q: Should we store imdbID for future OMDB integration? → A: Yes, store in AdditionalDetails JSON (not a dedicated column).
- Q: How should the Artists JSON structure store people (actors, directors, writers)? → A: Separate arrays: `{actors: [...], directors: [...], writers: [...]}`
- Q: What filtering capabilities are needed? → A: Title search, year range, runtime (less than/range), genre multi-select, artists multi-select. Filter logic: OR within each filter type, AND across different filter types. JSON query performance acceptable for expected collection sizes (low 1000s max).

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Add Movie to Collection (Priority: P1)

As a collector, I want to add a movie to my collection so I can track what physical media I own.

When adding a movie, I enter the title (required) and the system saves the movie to my personal collection. Additional metadata (year, runtime, genre, artists, description, image) can be populated manually or via future OMDB integration.

**Why this priority**: Adding movies is the foundational action - without it, the collection has no value. This is the core MVP.

**Independent Test**: Can be fully tested by adding a movie with just a title and verifying it appears in the collection. Delivers immediate value by letting users start cataloging.

**Acceptance Scenarios**:

1. **Given** I am logged in, **When** I add a movie with title "The Matrix", **Then** the movie appears in my collection
2. **Given** I am adding a movie, **When** I provide title and year (1999), **Then** all details are saved and visible
3. **Given** I am adding a movie, **When** I submit without a title, **Then** I see a validation error and the movie is not added
4. **Given** I am logged in, **When** I add a movie, **Then** only I can see it in my collection (not other users)

---

### User Story 2 - View and Filter Movie Collection (Priority: P2)

As a collector, I want to browse and filter my movie collection so I can see what I own and quickly find specific movies.

I can view a list of all movies in my collection showing key information (title, year, image). I can filter by title search, year range, runtime, genre, and artists. I can also view the full details of any individual movie including runtime, genre, artists, and description.

**Why this priority**: Viewing and filtering the collection is essential to derive value from adding movies. Users need to see what they've cataloged and find specific items.

**Independent Test**: Can be tested by viewing a collection with multiple movies and applying filters to verify correct results.

**Acceptance Scenarios**:

1. **Given** I have movies in my collection, **When** I view my collection, **Then** I see a list of all my movies with title, year, and image
2. **Given** I have movies in my collection, **When** I select a specific movie, **Then** I see all details including runtime, genre, artists, and description
3. **Given** I have no movies in my collection, **When** I view my collection, **Then** I see a helpful empty state message encouraging me to add my first movie
4. **Given** I have many movies, **When** I view my collection, **Then** movies are displayed in a paginated or scrollable list
5. **Given** I have movies in my collection, **When** I search for "matrix" in title, **Then** I see only movies with "matrix" in the title (case-insensitive)
6. **Given** I have movies in my collection, **When** I filter by year range 1990-2000, **Then** I see only movies released in that range
7. **Given** I have movies in my collection, **When** I filter by runtime less than 90 minutes, **Then** I see only movies under 90 minutes
8. **Given** I have movies in my collection, **When** I select genres "Comedy" and "Horror", **Then** I see movies that are Comedy OR Horror
9. **Given** I have movies in my collection, **When** I select artists "Actor A" and "Actor B", **Then** I see movies featuring Actor A OR Actor B
10. **Given** I have movies in my collection, **When** I filter by genre "Action" AND runtime < 120 min, **Then** I see only Action movies under 2 hours

---

### User Story 3 - Edit Movie Details (Priority: P3)

As a collector, I want to edit a movie's details so I can correct mistakes or update information.

I can modify any field of a movie I previously added, including title, year, runtime, genre, artists, and description.

**Why this priority**: Editing is important for data accuracy but secondary to adding and viewing. Users will occasionally need to fix typos or update formats.

**Independent Test**: Can be tested by editing an existing movie's title and verifying the change persists.

**Acceptance Scenarios**:

1. **Given** I have a movie in my collection, **When** I edit its title, **Then** the updated title is saved and displayed
2. **Given** I am editing a movie, **When** I clear the title field and save, **Then** I see a validation error (title required)
3. **Given** I am editing a movie, **When** I add a genre "Sci-Fi", **Then** the genre is saved
4. **Given** I edit a movie, **When** I view my collection, **Then** the changes are reflected immediately

---

### User Story 4 - Remove Movie from Collection (Priority: P4)

As a collector, I want to remove a movie from my collection when I no longer own it.

I can delete any movie from my collection. The system asks for confirmation before permanently removing it.

**Why this priority**: Removal is a less frequent action but necessary for collection accuracy. Lower priority than core add/view/edit flows.

**Independent Test**: Can be tested by removing a movie and verifying it no longer appears in the collection.

**Acceptance Scenarios**:

1. **Given** I have a movie in my collection, **When** I choose to remove it and confirm, **Then** the movie is permanently deleted from my collection
2. **Given** I choose to remove a movie, **When** I cancel the confirmation, **Then** the movie remains in my collection
3. **Given** I remove a movie, **When** I view my collection, **Then** the removed movie no longer appears

---

### Edge Cases

- What happens when a user tries to add a duplicate movie (same title and year)? System allows duplicates (user may own multiple copies)
- What happens if a user's session expires while editing? Unsaved changes are lost; user is prompted to log in again
- How does the system handle very long text? Fields have maximum lengths: Title (500), Description (4000), ImageUrl (2048), Artist names (200), Genre names (50). Text is truncated in list views but fully visible in detail view
- What happens if the user enters a future release year? System allows it (pre-orders, collector items)
- What happens when filters return no results? System displays a "no matches" message with option to clear filters

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST allow users to add a movie with at minimum a title
- **FR-002**: System MUST support optional fields: release year, runtime, image URL, description, genre (multi-select), and artists
- **FR-003**: System MUST validate that title is not empty and does not exceed 500 characters when adding or editing
- **FR-004**: System MUST display a list view of all movies in a user's collection
- **FR-005**: System MUST display a detail view showing all information for a single movie
- **FR-006**: System MUST allow users to edit any field of their movies
- **FR-007**: System MUST allow users to delete movies from their collection
- **FR-008**: System MUST require confirmation before deleting a movie
- **FR-009**: System MUST ensure users can only view and manage their own movies (data isolation)
- **FR-010**: System MUST provide an empty state experience when collection has no movies
- **FR-011**: System MUST store genre as a multi-select field allowing multiple genres per movie
- **FR-012**: System MUST enforce field length limits: Title (500), Description (4000), ImageUrl (2048), Artist names (200 each), Genre names (50 each)
- **FR-013**: System MUST support filtering by title (partial text search, case-insensitive)
- **FR-014**: System MUST support filtering by year range (e.g., 1990-2000)
- **FR-015**: System MUST support filtering by runtime (less than, greater than, or range)
- **FR-016**: System MUST support filtering by genre with multi-select (OR logic within selection)
- **FR-017**: System MUST support filtering by artists (actors/directors) with multi-select (OR logic within selection)
- **FR-018**: System MUST combine different filter types using AND logic (e.g., genre OR'd internally, then AND'd with runtime filter)

### Key Entities

- **Movie**: Represents a physical movie in a user's collection.
  - **Core columns** (queryable/filterable): Title (required, max 500 chars), ReleaseYear, Runtime, ImageUrl (max 2048 chars), Description (max 4000 chars)
  - **JSON: Artists** - Object with separate arrays: `{actors: [...], directors: [...], writers: [...]}`. Each name max 200 chars. For future media types: books use `{authors: [...]}`, music uses `{artists: [...], composers: [...]}`
  - **JSON: Genre** - Array of genres (multi-select); e.g., ["Action", "Sci-Fi"]. Each genre max 50 chars
  - **JSON: AdditionalDetails** - Catch-all for other metadata (imdbID, Rated, Awards, BoxOffice, Language, Country, etc.)
  - **System fields**: Owner (user ID), DateAdded
- **User**: The person who owns the collection. Each user has their own isolated collection of movies. (Defined in authentication feature)

## Assumptions

- User authentication exists and provides user identity context (to be implemented in a separate feature)
- This feature focuses on manual entry; OMDB integration for auto-populating movie details is a separate feature
- JSON column queries are acceptable for filtering performance (expected collection size: low 1000s max per user)
- No sorting options are included in this feature (default sort by date added, newest first)
- No bulk operations (mass delete, import) are included in this feature

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Users can add a movie to their collection in under 30 seconds
- **SC-002**: Users can locate any movie in their collection within 10 seconds (for collections under 100 movies)
- **SC-003**: 95% of users successfully add their first movie without errors on first attempt
- **SC-004**: Users can view, edit, and delete movies with no more than 3 clicks from the collection list
- **SC-005**: System supports collections of at least 1,000 movies per user without degraded usability
