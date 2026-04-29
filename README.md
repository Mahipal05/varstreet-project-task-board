# VarStreet Project Task Board

A full-stack Project Task Board application built for the VarStreet React + ASP.NET Core take-home assignment. It delivers a lightweight Jira/Trello-style workflow where users can create projects, manage tasks, add comments, and monitor progress from a dashboard.

## Stack

- Frontend: React, React Router, Vite
- Backend: ASP.NET Core Web API (.NET 8)
- Database: SQLite
- ORM: Entity Framework Core

## What’s Included

- Dashboard summary with total projects, total tasks, status breakdown, overdue count, and upcoming due tasks
- Project CRUD with case-insensitive unique project names
- Task CRUD scoped to projects
- Comment create/list/delete on task detail
- Task filtering, sorting, and pagination
- Global API error handling with structured validation responses
- EF Core migration checked into source control
- Automatic migrations and seed data on first run
- Automatic `CreatedAt` / `UpdatedAt` handling in `SaveChanges` / `SaveChangesAsync`
- React Context-based notifications and a reusable `useApi` hook

## Solution Structure

```text
varstreet-task-board/
├── TaskBoard.Api/
│   ├── Common/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Middleware/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   └── Program.cs
├── task-board-ui/
│   ├── src/components/
│   ├── src/context/
│   ├── src/hooks/
│   ├── src/pages/
│   ├── src/services/
│   └── src/App.jsx
└── README.md
```

## Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm

## Backend Setup

```powershell
cd TaskBoard.Api
dotnet restore
dotnet build
dotnet run
```

The API runs on:

- `http://localhost:5186`

### EF Core migration commands

The project already includes the initial migration, but these are the commands to work with migrations locally:

```powershell
cd TaskBoard.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

If `dotnet ef` is not installed yet:

```powershell
dotnet tool install --global dotnet-ef
```

### Seeding

- On startup, the API automatically applies migrations and seeds the database if it is empty.
- Seed data includes sample projects, tasks, comments, overdue work, and upcoming due dates so the UI is populated immediately.

## Frontend Setup

```powershell
cd task-board-ui
copy .env.example .env
npm install
npm run dev
```

The frontend runs on:

- `http://localhost:5173`

### Production build

```powershell
cd task-board-ui
npm run build
```

## API Notes

- Base URL is configurable through `VITE_API_BASE_URL`
- Validation errors return a JSON payload with an `errors` object keyed by field name
- Duplicate project names return `409 Conflict`
- Unhandled exceptions return a generic `500` response without leaking stack traces

## Assumptions and Design Decisions

- Task due dates are validated as today-or-future on create; updates allow past dates so existing overdue tasks can still be edited.
- Project name uniqueness is treated case-insensitively.
- The SQLite database is stored in a writable local directory chosen at runtime:
  `%TEMP%\\VarStreetTaskBoard` is used first, with a fallback to `TaskBoard.Api/App_Data` if needed.
- Delete actions in the UI use confirmation dialogs to prevent accidental removal.
- The frontend defaults to `http://localhost:5186/api` if no `VITE_API_BASE_URL` is provided.

## Verification Completed

- `dotnet build TaskBoard.Api/TaskBoard.Api.csproj`
- `npm run build`
- Live API smoke tests against:
  - `GET /api/dashboard`
  - `GET /api/projects`
  - `GET /api/projects/1/tasks?status=InProgress&sortBy=priority&sortDir=desc&page=1&pageSize=5`
  - `GET /api/tasks/1`
