# CLAUDE.md

Guidance for AI coding agents (Claude Code and others) working in this repository.

## Project

**Overload** is an Android workout tracker (in the spirit of FitNotes) with an AI coach that
analyzes training statistics and recommends changes (load, volume, exercise selection, deloads).
It is also a portfolio project showcasing C#, .NET, React, SQL Server and agentic AI coding,
so code quality, tests and clear commit history matter as much as features.

## Stack

| Area | Tech | Path |
| --- | --- | --- |
| Backend API | ASP.NET Core Web API on .NET 10 (LTS), C# | `src/api/Overload.Api` |
| Data access | EF Core 10 + SQL Server 2025 | `src/api/Overload.Api/Data` |
| API tests | xUnit + `WebApplicationFactory` integration tests | `tests/Overload.Api.Tests` |
| Mobile app | React Native with Expo (TypeScript), Android first | `src/mobile` |
| Web dashboard | React + TypeScript + Vite | `src/web` |
| AI | Claude API, called **only from the backend** (never from clients) | not yet implemented |
| Local DB | Native SQL Server (Windows auth) or Docker (`docker-compose.yml`) | |

## Repository layout

```
Overload.slnx            .NET solution (API + tests)
global.json              pins the .NET SDK (10.0.x)
docker-compose.yml       SQL Server 2025 container on host port 1434
src/api/Overload.Api     ASP.NET Core Web API
src/mobile               Expo app (has its own AGENTS.md with Expo-specific rules)
src/web                  Vite + React dashboard
tests/Overload.Api.Tests API tests
```

## Commands

Run from the repository root unless noted.

```bash
# .NET
dotnet build                       # build solution
dotnet test                        # run all tests
dotnet run --project src/api/Overload.Api   # API on http://localhost:5195 (health: /health)

# Database (Docker option)
cp .env.example .env               # then set MSSQL_SA_PASSWORD
docker compose up -d --wait

# EF Core migrations (needs: dotnet tool install --global dotnet-ef)
dotnet ef migrations add <Name> --project src/api/Overload.Api
dotnet ef database update --project src/api/Overload.Api

# Web (src/web)
npm install && npm run dev         # dev server
npm run lint && npm run build      # lint + type-check + build

# Mobile (src/mobile)
npm install && npm run android     # Expo dev server, opens on Android device/emulator
npm run typecheck
npx expo install <package>         # always use this instead of npm install for Expo deps
```

## Conventions

- **Language:** all code, comments, commits, PRs and docs in **English**.
- **i18n:** every user-facing string goes through i18next (`t('key')`). English (`en`) is the
  default and source of truth; keep `pt-BR` in sync. Locale files live in `src/*/src/i18n/locales/`.
- **Commits:** [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`,
  `chore:`, `docs:`, `test:`, `refactor:`). One logical change per commit.
- **Branches / PRs:** work on a feature branch, open a PR against `main`, CI must pass.
  Tasks are tracked as GitHub Issues in a GitHub Project; reference the issue in the PR.
- **C#:** nullable reference types on, file-scoped namespaces, primary constructors where they
  help, async all the way, no warnings (`dotnet build -warnaserror` must pass).
- **API:** controllers under `Controllers/`, EF configuration via `IEntityTypeConfiguration<T>`
  classes (picked up automatically by `OverloadDbContext`).
- **TypeScript:** `strict` mode, function components and hooks, no `any`.
- **Tests:** add or update tests with every behavior change. Prefer integration tests through
  `WebApplicationFactory<Program>` for endpoints.
- **Secrets:** never commit secrets. Use `.env` (Docker), `dotnet user-secrets` (API keys,
  connection strings with passwords) or environment variables. Only `.env.example` is committed.

## Database configuration

The API reads the `ConnectionStrings:Overload` setting.

- **Native SQL Server (default in `appsettings.Development.json`)**:
  `Server=localhost;Database=Overload;Trusted_Connection=True;TrustServerCertificate=True`
- **Docker**: override with user secrets, for example
  `dotnet user-secrets set "ConnectionStrings:Overload" "Server=localhost,1434;Database=Overload;User Id=sa;Password=<your password>;TrustServerCertificate=True" --project src/api/Overload.Api`

## Definition of done

`dotnet build -warnaserror`, `dotnet test`, `npm run lint && npm run build` (web) and
`npm run typecheck` (mobile) all pass, and new strings exist in both `en` and `pt-BR`.
