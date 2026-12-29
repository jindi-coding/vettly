# Vettly

Vettly is a vetted-workforce marketplace with a .NET API, a Next.js web client, and an Expo mobile client. All three applications live in this repository and can be developed independently.

## Project structure

| Application | Directory | Technology |
| --- | --- | --- |
| Backend API | `vettly.backend/` | ASP.NET Core, Entity Framework Core, SQL Server |
| Web frontend | `vettly-frontend/` | Next.js, React, Redux Toolkit, TypeScript |
| Mobile app | `vettly.mobile/` | Expo, React Native, TypeScript |

Repository-wide CI, Docker Compose files, agent guidance, and shared brand assets remain at the repository root. The standalone billing client is preserved at `vettly-frontend/packages/billing-client/`.

## Prerequisites

- .NET 10 SDK
- Node.js and npm
- SQL Server, or Docker Desktop for the local Compose stack
- Expo tooling or Android Studio/Xcode for mobile development

## Getting started

Install and run each application in a separate terminal.

In VS Code, press `Ctrl+Shift+B` to run the default `Vettly: Start All` task. The backend, web application, and mobile application open in dedicated integrated-terminal panes. The web application runs on `http://localhost:3001`. Individual tasks are also available from **Terminal > Run Task...**.

### Backend API

```powershell
cd vettly.backend
dotnet restore Vettly.sln
dotnet run --project Vettly.Web
```

Run backend checks with:

```powershell
dotnet build Vettly.sln --configuration Release
dotnet test Vettly.sln --configuration Release
dotnet format Vettly.sln --verify-no-changes --severity error
```

### Web frontend

```powershell
cd vettly-frontend
Copy-Item .env.example .env.local
npm install
npm run dev
```

Useful checks:

```powershell
npm run lint
npm run typecheck
npm run build
```

### Mobile app

```powershell
cd vettly.mobile
Copy-Item .env.example .env
npm install
npm start
```

Use the Expo terminal to select a target, or run `npm run android`, `npm run ios`, or `npm run web`.

### Full local stack

From the repository root:

```powershell
docker compose up --build
```

## Agent guidance

Repository-wide instructions live in `AGENTS.md`. Project-specific skills are under `.agent/skills/` and should be used for backend, frontend, release, and architecture work.

## Working with Git

Run Git commands from the repository root so changes across all three applications are committed together. Never commit local environment files, credentials, signing keys, dependency directories, or build output.
