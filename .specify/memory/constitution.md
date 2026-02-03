<!--
SYNC IMPACT REPORT
==================
Version change: 0.0.0 → 1.0.0
Bump rationale: Initial constitution creation (MAJOR - first release)

Modified principles: N/A (initial creation)
Added sections:
  - Core Principles (7 principles)
  - Technology Stack
  - Development Workflow
  - Governance

Removed sections: N/A (initial creation)

Templates requiring updates:
  - .specify/templates/plan-template.md ✅ Compatible (Constitution Check section exists)
  - .specify/templates/spec-template.md ✅ Compatible (no constitution-specific references)
  - .specify/templates/tasks-template.md ✅ Compatible (no constitution-specific references)

Follow-up TODOs: None
==================
-->

# Hardcopy Constitution

## Core Principles

### I. Clean Architecture

The backend MUST follow Clean Architecture as defined by Microsoft's guidance for modern web applications. This means:

- **Domain Layer**: Contains entities, value objects, and domain logic with zero external dependencies
- **Application Layer**: Contains use cases, interfaces, and DTOs; depends only on Domain
- **Infrastructure Layer**: Contains EF Core implementations, external service integrations; implements Application interfaces
- **API Layer**: Contains controllers, middleware, and request/response models; depends on Application

Rationale: Clean Architecture ensures testability, maintainability, and independence from frameworks and databases.

### II. API-First Design

All backend functionality MUST be exposed through versioned, documented REST APIs:

- All endpoints MUST be prefixed with `/api/v1/`
- All endpoints MUST have complete Swagger/OpenAPI documentation including request/response schemas, error codes, and examples
- API contracts MUST be defined before implementation begins
- Breaking changes require a new API version

Rationale: Clear API contracts enable frontend/backend parallel development and support future mobile apps or third-party integrations.

### III. Test-Driven Development

Testing is mandatory for all new functionality:

- **Backend**: xUnit for unit and integration tests
- **Frontend**: Jest for component and unit tests
- Tests MUST cover: business logic, API endpoints, data validation, error handling
- Code coverage is encouraged but not enforced by tooling

Rationale: Tests provide confidence for refactoring and catch regressions early.

### IV. Structured Observability

The application MUST implement structured logging using Serilog:

- All significant operations MUST be logged with appropriate severity levels
- Logs MUST include correlation IDs for request tracing
- Log output MUST be compatible with Azure Application Insights
- Sensitive data (passwords, tokens, PII) MUST NOT appear in logs
- Logs messages should be short. Context objects should provide important details. 

Rationale: Structured logging enables effective debugging, monitoring, and alerting in production.

### V. Secure by Default

Security MUST be considered in all design decisions:

- Authentication via Google SSO and local accounts (email/password)
- All secrets MUST be externalized (Azure Key Vault in production, user-secrets in development)
- Input validation MUST occur at API boundaries
- SQL injection prevention through parameterized queries (EF Core)
- HTTPS required for all production traffic

Rationale: Security vulnerabilities are costly to fix after deployment and can destroy user trust.

### VI. Iterative Development

Development MUST proceed in small, focused increments:

- Commits SHOULD be small and focused on a single concern
- Each commit SHOULD leave the codebase in a working state
- Features SHOULD be developed as vertical slices (UI to database) where practical
- Start simple; add complexity only when justified by concrete requirements

Rationale: Small commits reduce merge conflicts, simplify code review, and make bisecting bugs easier.

### VII. Future-Ready Design

The architecture MUST accommodate planned future capabilities without over-engineering:

- Data model MUST support multiple media types (movies first, then books, music)
- User data model MUST support future social features (sharing, friends, lending)
- External API integration (OMDB) MUST be abstracted behind interfaces
- Database schema MUST be migration-friendly for incremental changes

Rationale: Designing for known future requirements prevents costly rewrites while avoiding speculative complexity.

### VIII. Frontend Simplicity

Frontend development SHOULD favor simplicity and readability:

- Use a single high-level component library (Material UI) for consistent styling and accessibility
- PREFER straightforward HTML and standard React patterns over additional frameworks or abstractions
- Avoid dependency proliferation; each new library must justify its inclusion
- Components SHOULD be self-contained and easy to understand without deep framework knowledge

Rationale: Simple, readable frontend code is easier to maintain and debug, especially for developers less experienced with React.

## Technology Stack

The following technologies are mandated for this project:

| Layer | Technology | Version/Notes |
|-------|------------|---------------|
| Backend Runtime | .NET | 9.x |
| Backend Framework | ASP.NET Core | With minimal APIs or controllers |
| ORM | Entity Framework Core | Code-first migrations |
| Database | SQL Server | Azure SQL in production |
| Frontend | React | With Material UI for components |
| Frontend Testing | Jest | Unit and component tests |
| Backend Testing | xUnit | Unit and integration tests |
| Logging | Serilog | With Azure App Insights sink |
| API Documentation | Swagger/OpenAPI | Via Swashbuckle |
| External Data | OMDB API | Movie metadata |
| Secrets (Production) | Azure Key Vault | |
| Hosting (Production) | Azure | App Service or Container Apps |
| CI/CD | GitHub Actions | Build, test, deploy pipelines |

### Dependency Management

When resolving package version conflicts or compatibility issues:

- **PREFER upgrading** to the latest compatible versions over downgrading
- Keep dependencies current to benefit from security patches, performance improvements, and bug fixes
- When upgrading causes breaking changes, adapt the code to the new API rather than pinning to old versions
- Document any version constraints that cannot be upgraded with the reason why

Rationale: Staying current reduces technical debt accumulation and security vulnerabilities from outdated packages.

### Technical Constraints

Known limitations that affect implementation decisions:

- **EF Core InMemory Provider**: Does not support JSON column queries (JSON_VALUE, OPENJSON). Integration tests use InMemory, so complex JSON filtering must be done client-side or use alternative test strategies.
- **Value Converters vs ToJson()**: EF Core's `ToJson()` is incompatible with InMemory provider; use value converters with `HasConversion()` for JSON serialization in entities that need InMemory test support.

## Development Workflow

### Git Practices

- Branch names SHOULD follow pattern: `feature/description` or `fix/description`
- Commits MUST be atomic and focused
- Commit messages SHOULD be descriptive and reference related issues when applicable
- Pull requests SHOULD be reviewed before merging to main

### Code Organization

**Backend** (Clean Architecture layers):
```
src/
├── Hardcopy.Domain/           # Entities, value objects, domain interfaces
├── Hardcopy.Application/      # Use cases, DTOs, application interfaces
├── Hardcopy.Infrastructure/   # EF Core, external services, implementations
└── Hardcopy.Api/              # Controllers, middleware, Swagger config

tests/
├── Hardcopy.Domain.Tests/
├── Hardcopy.Application.Tests/
├── Hardcopy.Infrastructure.Tests/
└── Hardcopy.Api.Tests/
```

**Frontend**:
```
frontend/
├── src/
│   ├── components/
│   ├── pages/
│   ├── services/
│   └── hooks/
└── tests/
```

### Definition of Done

A feature is complete when:

1. All acceptance criteria from the specification are met
2. Unit tests pass
3. API documentation is updated (if applicable)
4. Code has been reviewed (if team > 1)
5. No known security vulnerabilities introduced

## Governance

### Authority

This constitution is the authoritative source for architectural and process decisions. All specifications, plans, and implementations MUST comply with these principles.

### Amendment Process

1. Propose changes with rationale
2. Evaluate impact on existing code and specifications
3. Update constitution version according to semantic versioning:
   - **MAJOR**: Principle removal or incompatible redefinition
   - **MINOR**: New principle or significant expansion
   - **PATCH**: Clarifications, typo fixes, non-semantic changes
4. Update dependent templates if affected

### Compliance

- All pull requests SHOULD be checked against constitution principles
- Violations MUST be documented with justification if unavoidable
- Unjustified violations are grounds for PR rejection

**Version**: 1.1.0 | **Ratified**: 2026-01-31 | **Last Amended**: 2026-02-01
