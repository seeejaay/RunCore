# ADR-0001: Adopt a Monorepo

## Status

Accepted

## Context

RunCore is an AI-powered running coach that provides personalized
training recommendations based on sports science principles,
the runner's goals, fitness level, and historical performance.

### Project Requirements

RunCore aims to provide an alternative to paid AI running coach
applications. It will initially consist of the following technologies:

- Next.js for the frontend application.
- ASP.NET Core 10 Web API for the backend application.
- PostgreSQL for relational data persistence.

### Development Constraints

The application is currently developed and maintained by a single
developer, with limited infrastructure resources and AWS as the
intended deployment platform.

The application is expected to initially support approximately
10 concurrent users, with future scalability improvements introduced
as part of its development and learning objectives.

Development and maintenance overhead should remain manageable while
supporting dependency updates, security patches, and framework upgrades.

### Architectural Requirements

The frontend and backend must support independent development,
builds, testing, and deployments.

Both applications will communicate through REST APIs with explicitly
defined contracts. Changes to either application should not require
redeploying the other when backward compatibility is maintained.

The architecture should accommodate future introduction of a
Backend for Frontend (BFF), background workers, and microservices
as requirements evolve.

## Decision

RunCore will adopt a polyglot monorepo strategy to maintain multiple
applications written in different programming languages within a
single Git repository.

Each application will maintain its own dependencies, configurations,
build processes, automated tests, and deployment pipelines.

Shared resources, including API contracts, development infrastructure,
Git hooks, engineering standards, and architectural documentation,
will be maintained within the same repository.

The repository will initially follow this structure:

- apps/web/ — Next.js frontend.
- apps/api/ — ASP.NET Core backend.
- contracts/ — API contract definitions.
- infrastructure/ — Infrastructure configurations.
- docs/ — Technical documentation and architecture decisions.
- .github/workflows/ — CI/CD workflows.

Application boundaries will be maintained through explicit contracts
and independent build processes.

## Alternatives Considered

### Polyrepo

A polyrepo strategy would provide independent Git histories,
repository permissions, release management, and application ownership.

However, maintaining multiple repositories would introduce additional
administrative overhead, cross-repository coordination, contract
distribution, and dependency version management.

Given that RunCore is currently maintained by a single developer,
these benefits do not justify the additional complexity.

### Hybrid Repository

A hybrid repository strategy would allow closely related applications
to remain within a monorepo while independently maintaining specialized
services or infrastructure in separate repositories.

Although this approach provides flexibility, RunCore currently has
no independent development teams or repository-level access
requirements that justify this separation.

This approach may be reconsidered as the application evolves.

## Consequences

### Positive

- Simplifies repository administration and local development.
- Supports atomic commits across multiple applications.
- Simplifies API contract synchronization between frontend
  and backend applications.
- Centralizes engineering standards, Git hooks, and documentation.
- Simplifies local infrastructure orchestration through Docker Compose.
- Improves visibility across the entire codebase.

### Negative

- Repository size and maintenance overhead may increase as
  additional applications and services are introduced.
- CI/CD workflows require selective execution to prevent
  unnecessary builds and tests.
- Repository-level access control is less granular.
- Accidental coupling between applications may occur without
  clearly enforced architectural boundaries.
- Maintaining multiple technology stacks requires additional
  tooling and configuration.

## Reconsideration Criteria

This decision should be revisited when:

- Multiple autonomous development teams require independent
  repository ownership.
- Infrastructure or application components require restricted
  repository-level access.
- Repository growth significantly affects development productivity.
- CI/CD execution times become difficult to manage despite
  pipeline optimization.
- Specialized services require independent governance that cannot
  be adequately supported by the existing repository structure.
