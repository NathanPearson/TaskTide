# 🧭 TaskTide

TaskTide is a full-stack **tasks & projects** app built with **.NET 9 (Web API + EF Core)** and **React 19 (TypeScript, Vite, MUI 7)**.  
It uses a **clean architecture** split into Domain, Application, Infrastructure, API, and a separate web front-end.

---

## 🏗 Architecture

````
## 🏗 Architecture

![Architecture diagram](./docs/architecture.svg)

### Overview

This project follows a clean, layered architecture with clear separation of concerns:

- Web (React + Vite)
   - Pages and small hooks call the API via typed REST wrappers in `web/src/api`.
   - Auth flow: `LoginPage` calls `/api/auth/login`, stores the returned JWT in localStorage as `tt:token`, and `authFetch` attaches Authorization headers on subsequent requests.

- API (ASP.NET Core)
   - Controllers (e.g., `TasksController`, `ProjectsController`, `AuthController`) orchestrate use-cases and map domain entities to DTOs.
   - Middleware includes JwtBearer authentication, Authentication and Authorization middleware. UnitOfWorkActionFilter commits changes after successful controller actions.
   - `CurrentUser` (in `TaskTide.Api.Auth`) reads the NameIdentifier claim from HttpContext and is registered as `ICurrentUser` for DI. AppDbContext query filters use `CurrentUser.Id` to scope data to the logged-in user.

- Application & Domain
   - `TaskTide.Application` contains abstractions (repository interfaces) for testability and clear contracts.
   - `TaskTide.Domain` contains rich entities (`Project`, `TaskItem`) that own their behavior (soft-delete, complete, move, etc.).

- Infrastructure
   - `TaskTide.Infrastructure` contains EF Core implementations (`AppDbContext`, `EfTaskRepository`, `EfProjectRepository`).
   - Global query filters applied in `AppDbContext.OnModelCreating` ensure soft-deleted entities are excluded and that only entities owned by the current user are visible.

### How auth works (sequence)

1. Client posts credentials to POST /api/auth/login.
2. API validates and returns a TokenResponse containing a JWT.
3. Client stores the token (localStorage key `tt:token`).
4. Client uses `authFetch` to attach `Authorization: Bearer <token>` to authenticated requests.
5. Server JwtBearer middleware validates the token and populates HttpContext.User.
6. `CurrentUser` reads claim values (NameIdentifier) and exposes `ICurrentUser` to application services.
7. `AppDbContext` global query filters use `ICurrentUser.Id` to scope queries to a user's data.

### Seed data & development notes

- Development includes a seeder that creates two users and sample data (Alice and Bob). See "Run locally" for credentials.
- Seeder also creates sample deleted projects/tasks and some completed tasks for testing.

### Design choices (summary)

- Entities own behavior (no anemic models).
- Repositories hide EF Core and provide _including-deleted_ accessors for soft-delete flows.
- Controllers map Domain → DTOs and orchestrate use-cases; no EF-specific casts in controllers.
- React uses small hooks per resource and dumb components that render data and raise intents.


### Prereqs

- **.NET SDK 9.0+**
- **Node 18+** (or newer), **npm** (or yarn/pnpm)
- EF Core tools: `dotnet tool install --global dotnet-ef` (optional but handy)

### Launch full application

- **From the parent directory of where you cloned the repo**

```bash
cd TaskTide
npm run dev
````

### 1) Start the API

```bash
cd TaskTide.Api
dotnet restore
dotnet ef database update
dotnet run
```

- API default dev URL: **https://localhost:7043**

### Seeded users (development)

The development seed creates two users you can use to sign in from the web UI:

- alice@tasktide.local / alice123
- bob@tasktide.local / bob123

After starting the API in Development the seeder runs automatically (in-memory DB) and the web app will be able to login with one of the above accounts. The UI stores the JWT in localStorage under the key `tt:token`.

### 2) Start the web app

```bash
cd web
npm i
npm run dev
```

- Dev server: **http://localhost:5173**
- API proxy via Vite config

---

## ✅ Features implemented

### Tasks

- Create, list, complete, soft delete, restore
- Move to project
- Project indicator chip (color + name)
- Deleted tasks accordion auto-refreshes

### Projects

- Create, rename, recolor
- Soft delete, restore
- Navigate to project tasks
- Deleted projects accordion auto-refreshes
- "Back to Tasks" navigation

### Frontend

- React 19 + Vite + MUI 7
- Typed models + custom hooks
- Responsive grid/stack layout
- Auto-refresh after mutations

### Backend

- .NET 9 + EF Core soft-delete filters
- DTO mapping via `FromDomain()`
- Repository abstraction per entity

---

## 🚀 Roadmap (coming soon)

- Task priorities & sorting
- Due-date reminders
- Project archive vs delete
- Drag-and-drop task reordering

---

## 📜 License

MIT © 2025 Nathan

---

## ❤️ Thanks

Built with **.NET 9**, **EF Core**, **React 19**, **Vite**, and **MUI 7**.
