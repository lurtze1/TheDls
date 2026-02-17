# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

TheDls is a full-stack application for tracking daily word game scores (Wordle and Scrandle). It uses a Vue 3 + TypeScript frontend with an ASP.NET Core 10 backend and PostgreSQL database.

## Build & Development Commands

### Backend (.NET)
```bash
cd TheDls.Server
dotnet build              # Build the project
dotnet run                # Run with SPA proxy (auto-starts frontend)
dotnet ef migrations add <Name>  # Create new migration
```

### Frontend (Vue/Vite)
```bash
cd thedls.client
npm install               # Install dependencies
npm run dev               # Start Vite dev server
npm run build             # TypeScript check + production build
npm run type-check        # Run vue-tsc type checking only
npm run lint              # ESLint with auto-fix
```

### Podman (Docker-compatible)
```bash
docker-compose up --build                           # Production build
docker-compose -f docker-compose.yml -f docker-compose.dev.override.yml up  # Development
```
Note: This project uses Podman, which emulates Docker/docker-compose commands.

### Database
- PostgreSQL runs in Podman on port 5432
- EF Core migrations auto-apply in Development mode
- Connection string in `appsettings.Development.json`

### Secrets Setup (Required before first run)
```bash
# Windows (PowerShell)
.\scripts\create-secrets.ps1

# Linux/macOS
./scripts/create-secrets.sh
```
This creates Podman native secrets for: `db_name`, `db_user`, `db_password`, `google_client_id`, `google_client_secret`

## Architecture

### Backend Structure (TheDls.Server/)
- **Program.cs**: App configuration, endpoint registration, middleware setup
- **Database/TheDlsDb.cs**: EF Core DbContext with WordleScores and ScrandleScores entities
- **EndPoints/**: API endpoint definitions organized by feature (WordleScores/, ScrandleScores/)
- **Models/**: Entity classes with base class in Models/Abstracts/Entity.cs (provides Guid Id)
- **Migrations/**: EF Core migrations (auto-applied in dev)
- **Extensions/MigrationExtensions.cs**: Helper for auto-migration

### Frontend Structure (thedls.client/src/)
- **App.vue**: Root component displaying both score trackers
- **components/**: Feature components (WordleScore.vue, ScrandleScore.vue) and reusable base components in base/
- **composables/**: Vue 3 composition API utilities (useScoreForm.ts, useScoreTracking.ts)

### API Endpoints
- `POST/GET /api/wordlescores` - Submit or retrieve today's Wordle score
- `POST /api/wordlescores/clear` - Clear today's Wordle score
- `POST/GET /api/scrandlescores` - Submit or retrieve today's Scrandle score
- `POST /api/scrandlescores/clear` - Clear today's Scrandle score

## Key Patterns

- **One-per-day model**: Unique constraint prevents multiple score submissions per day
- **Parse-on-paste**: Score components auto-parse pasted game results
- **Composition API**: State management via composables, no Vuex/Pinia
- **SPA Proxy**: Backend proxies to frontend dev server during development (configured in .csproj)
- **Entity inheritance**: All entities extend Entity base class for common Id property

## Development Environment

- Frontend dev server runs on port 10000 (configurable via `DEV_SERVER_PORT` env var)
- Backend runs on ports 5000 (HTTP) / 5001 (HTTPS)
- Vite proxies `/api` requests to backend
- HTTPS certificates auto-generated from ASP.NET config
