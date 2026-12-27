# Overload

> Track your workouts. Let AI help you progress.

**Overload** is a workout tracker inspired by FitNotes, running on Android and the web (iOS-ready), with an AI coach that analyzes
your training history (volume, intensity, PRs, consistency) and recommends changes to your program.

It is also a portfolio project: an end-to-end showcase of **C#**, **ASP.NET Core / .NET**,
**SQL Server**, **React** and **agentic AI-assisted development**.

> **Status:** project scaffolding. Features are tracked in GitHub Issues.

## Architecture

```
         ┌─────────────────────────────────┐
         │ Overload app (one codebase)     │
         │ Expo + React Native + NativeWind│
         │ Android · Web · iOS (later)     │
         └────────────────┬────────────────┘
                          │ HTTPS / JSON
                ┌─────────▼──────────┐        ┌──────────────┐
                │ ASP.NET Core API   │───────▶│  Claude API  │
                │ .NET 10 + EF Core  │        │ (AI coach)   │
                └─────────┬──────────┘        └──────────────┘
                ┌─────────▼──────────┐
                │ SQL Server 2025    │
                └────────────────────┘
```

| Folder | What it is |
| --- | --- |
| `src/api/Overload.Api` | ASP.NET Core Web API (.NET 10 LTS), EF Core, SQL Server |
| `tests/Overload.Api.Tests` | xUnit integration tests |
| `src/app` | Universal app built with Expo (TypeScript): Android, web and, later, iOS |

The app uses [Expo Router](https://docs.expo.dev/router/introduction/) for navigation (real URLs on
the web), [NativeWind](https://www.nativewind.dev/) for Tailwind CSS styling on every platform and
[React Native Reusables](https://reactnativereusables.com/) (the React Native port of shadcn/ui)
for UI components, themed with Fluent 2-inspired colors.

The app is in English by default and support switching language (currently English and
Brazilian Portuguese) through [i18next](https://www.i18next.com/).

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js 22 LTS](https://nodejs.org/) (or newer LTS)
- SQL Server 2025: a native install **or** [Docker](https://www.docker.com/)
- For Android: Android Studio with an emulator, or a physical device (see note below)

## Getting started

### 1. Database

Pick one of the two options.

**Option A: native SQL Server (Windows authentication).** Nothing to configure:
`appsettings.Development.json` already points to `localhost` with `Trusted_Connection=True`.

**Option B: Docker.** The container listens on host port **1434**, so it can run side by side
with a native instance on 1433.

```bash
cp .env.example .env            # set a strong MSSQL_SA_PASSWORD
docker compose up -d --wait
dotnet user-secrets set "ConnectionStrings:Overload" \
  "Server=localhost,1434;Database=Overload;User Id=sa;Password=<your password>;TrustServerCertificate=True" \
  --project src/api/Overload.Api
```

### 2. API

```bash
dotnet build
dotnet test
dotnet run --project src/api/Overload.Api
# → http://localhost:5195/health  returns "Healthy"
# → http://localhost:5195/openapi/v1.json  (OpenAPI document, Development only)
```

**API keys (AI coach only).** The API and the tests run without them. Store them in user secrets,
outside the repository:

```bash
dotnet user-secrets set "Anthropic:ApiKey" "<your key>" --project src/api/Overload.Api
dotnet user-secrets set "OpenAI:ApiKey" "<your key>" --project src/api/Overload.Api
```

### 3. App (web and Android)

```bash
cd src/app
npm install
npm run web        # opens in the browser
npm run android    # opens on an Android emulator or device
```

`npm run build:web` exports a static web build to `src/app/dist`. iOS builds can be made later
with [EAS Build](https://docs.expo.dev/build/introduction/), which does not require a Mac.

> **Note:** the app uses Reanimated (required by NativeWind). If the Expo Go version on your
> device does not match the project's SDK, use a development build (`npx expo run:android`).

## Development

- AI agent guidance and project conventions: [`CLAUDE.md`](CLAUDE.md)
- AI coach design and reasons: [`docs/ai-coach-decisions.md`](docs/ai-coach-decisions.md)
- Commits follow [Conventional Commits](https://www.conventionalcommits.org/)
- CI (GitHub Actions) builds and tests the API and the app (typecheck, lint, web export) on every PR
