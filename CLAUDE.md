# CLAUDE.md

Guidance for AI coding agents (Claude Code and others) working in this repository.

## Work split

This is a learning and portfolio project: the developer builds the core features by hand,
and AI agents assist.

**The developer implements.** Agents guide, explain and review, but never write this code,
even when asked to:
- Domain logic: exercise library, workout logging, set tracking
- Data models and EF Core migrations
- API endpoints and controllers
- MCP server
- AI coach prompts and the Claude API integration
- App screens, navigation, state management and data flow

For these, agents suggest the approach, explain trade-offs and show small examples of a
concept, never the full solution.

**Agents may implement:**
- Project scaffolding and boilerplate
- CI/CD (GitHub Actions) and infrastructure (Docker, Bicep)
- Test plumbing: fixtures, factories, helpers (the developer writes the assertions)
- Linting, formatting and editor tooling (including `.vscode/`)
- Documentation
- Dependency updates and version bumps

**Reviews** are thorough and critical, like a senior teammate's: bugs, naming, missing tests,
C# and React idioms. Point out problems; do not silently rewrite the developer's code.

## Project

**Overload** is a workout tracker for Android and the web (iOS-ready) (in the spirit of FitNotes) with an AI coach that
analyzes training statistics and recommends changes (load, volume, exercise selection, deloads).
It is also a portfolio project showcasing C#, .NET, React, SQL Server and agentic AI coding,
so code quality, tests and clear commit history matter as much as features.

## Stack

| Area | Tech | Path |
| --- | --- | --- |
| Backend API | ASP.NET Core Web API on .NET 10 (LTS), C# | `src/api/Overload.Api` |
| Data access | EF Core 10 + SQL Server 2025 | `src/api/Overload.Api/Data` |
| API tests | xUnit + `WebApplicationFactory` integration tests | `tests/Overload.Api.Tests` |
| App (Android, web, iOS later) | One universal Expo app: React Native + React Native Web, Expo Router (TypeScript) | `src/app` |
| UI | NativeWind (Tailwind CSS v3) + React Native Reusables (shadcn/ui port), Fluent 2-inspired theme | `src/app/src/components/ui` |
| AI | Claude API and OpenAI embeddings, called **only from the backend** (never from clients). Decisions: `docs/ai-coach-decisions.md` | `src/api/Overload.Api/Coach` (setup only) |
| Hosting (planned) | Azure: App Service, Azure SQL, Static Web Apps, Key Vault, Application Insights, Bicep | not yet implemented |
| Local DB | Native SQL Server (Windows auth) or Docker (`docker-compose.yml`) | |

## Repository layout

```
Overload.slnx            .NET solution (API + tests)
global.json              pins the .NET SDK (10.0.x)
docker-compose.yml       SQL Server 2025 container on host port 1434
src/api/Overload.Api     ASP.NET Core Web API
src/app                  Universal Expo app (has its own AGENTS.md with Expo-specific rules)
  src/app/               Expo Router routes (every file is a screen; _layout.tsx = navigator)
  src/components/ui/     React Native Reusables components (owned code, edit freely)
  src/lib/               cn() helper, theme tokens
  src/i18n/              i18next setup and locale files
  src/global.css         Tailwind entry + theme CSS variables (light/dark)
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

# EF Core migrations (dotnet-ef is a local tool pinned in dotnet-tools.json)
dotnet tool restore                # once per clone, and after the tool version changes
dotnet ef migrations add <Name> --project src/api/Overload.Api
dotnet ef database update --project src/api/Overload.Api

# App (src/app)
npm install
npm run web                        # Expo dev server in the browser
npm run android                    # Expo dev server on Android device/emulator
npm run typecheck && npm run lint  # tsc + ESLint (eslint-config-expo, no warnings allowed)
npm run build:web                  # expo export --platform web -> dist/
npx expo install <package>         # always use this instead of npm install for Expo deps
```

## Conventions

- **Language:** all code, comments, commits, PRs and docs in **English**.
- **i18n:** every user-facing string goes through i18next (`t('key')`). English (`en`) is the
  default and source of truth; keep `pt-BR` in sync. Locale files live in `src/app/src/i18n/locales/`.
- **Commits:** [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`,
  `chore:`, `docs:`, `test:`, `refactor:`). One logical change per commit.
- **Branches / PRs:** work on a feature branch, open a PR against `main`, CI must pass.
  Tasks are tracked as GitHub Issues in a GitHub Project; reference the issue in the PR.
- **C#:** nullable reference types on, file-scoped namespaces, primary constructors where they
  help, async all the way, no warnings (`dotnet build -warnaserror` must pass).
- **API:** controllers under `Controllers/`, EF configuration via `IEntityTypeConfiguration<T>`
  classes (picked up automatically by `OverloadDbContext`).
- **TypeScript:** `strict` mode, function components and hooks, no `any`. Import app code via the
  `@/` alias (maps to `src/app/src/`).
- **UI:** one codebase for every platform. Build screens from `@/components/ui` and style with
  Tailwind classes (`className`), not `StyleSheet`. Use theme tokens (`bg-background`,
  `text-primary`, `border-border`…) instead of raw colors, so light/dark mode works. To add a
  Reusables component, copy it from https://reactnativereusables.com (NativeWind variant) into
  `src/components/ui`. Use `Platform.select` or `.web.tsx` / `.native.tsx` files only when a
  platform really needs different behavior.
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

`dotnet build -warnaserror`, `dotnet test`, and in `src/app` `npm run typecheck`,
`npm run lint` and `npm run build:web` all pass, and new strings exist in both `en` and `pt-BR`.
