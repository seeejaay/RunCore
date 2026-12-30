# RunCore

RunCore is an AI-powered running coach that provides personalized
training recommendations based on an athlete's goals, fitness
level, and running history.

## Project Status

Early development — repository and architecture foundation.

## Planned Features

- GPX file import and activity management
- Running performance analytics
- Personalized training plans
- AI-assisted workout reviews
- Adaptive training recommendations
- Training plan revision history

## Technology Stack

| Layer            | Technology            |
| ---------------- | --------------------- |
| Frontend         | Next.js, TypeScript   |
| Backend          | ASP.NET Core 10, C#   |
| Database         | PostgreSQL            |
| ORM              | Entity Framework Core |
| Containerization | Docker Compose        |
| CI/CD            | GitHub Actions        |
| AI               | Google Gemini         |

## Architecture

RunCore adopts a decoupled architecture organized within a
polyglot monorepo.

The frontend and backend will communicate through REST APIs
and maintain independent dependencies, builds, tests,
and deployment pipelines.

## Repository Structure

- apps/ — Application source code
- docs/ — Technical documentation and architecture decisions

## Architecture Decision Records

- [ADR-0001: Adopt a Monorepo](docs/decisions/0001-monorepo.md)

## Development Prerequisites

- Git
- Node.js
- .NET 10 SDK
- Docker Desktop with Docker Compose

## Getting Started

Development setup instructions will be added as applications
are initialized.
