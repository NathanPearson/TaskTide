# 🧭 TaskTide

TaskTide is a full-stack **tasks & projects** app built with **.NET 9 (Web API + EF Core)** and **React 19 (TypeScript, Vite, MUI 7)**.  
It uses a **clean architecture** split into Domain, Application, Infrastructure, API, and a separate web front-end.

---

## 🏗 Architecture

```
TaskTide.sln
├─ TaskTide.Domain/                # Pure domain model (no framework deps)
│  └─ Entities/
│     ├─ TaskItem.cs               # Behavior: Complete, MoveToProject, SoftDelete, Restore
│     └─ Project.cs                # Behavior: Rename, SetColor, SoftDelete, Restore
│
├─ TaskTide.Application/           # Use-case contracts
│  └─ Abstractions/
│     ├─ ITaskRepository.cs        # Get/List(…including deleted), Add/Update/Delete/Restore, SaveChanges
│     └─ IProjectRepository.cs
│
├─ TaskTide.Infrastructure/        # EF Core implementations
│  └─ Persistence/
│     ├─ AppDbContext.cs           # Global query filters: IsDeleted == false
│     ├─ EfTaskRepository.cs
│     └─ EfProjectRepository.cs
│
├─ TaskTide.Api/                   # ASP.NET Core Web API
│  ├─ Tasks/
│  │  ├─ TasksController.cs        # CRUD, Complete, Move, ListDeleted, Restore
│  │  └─ Dtos/TaskItemDto.cs
│  ├─ Projects/
│  │  └─ ProjectsController.cs     # CRUD, ListDeleted, Restore
│  └─ Program.cs                   # CORS, routing, DI, swagger (if enabled)
│
└─ web/                            # React (Vite + MUI)
   └─ src/
      ├─ api/                      # REST wrappers (tasks.ts, projects.ts)
      ├─ components/               # TaskList, TaskForm, ProjectList, Deleted*List, MoveTaskMenu
      ├─ hooks/                    # useTasks, useProjects, useDeletedTasks, useDeletedProjects
      ├─ models/                   # Typed DTOs mirroring API
      ├─ pages/                    # TasksPage, ProjectsPage
      ├─ App.tsx                   # AppBar, routes, theme
      └─ main.tsx                  # React entry
```

### Design choices

- **Entities own behavior** (no anemic models).
- **Repositories** hide EF Core and provide _including-deleted_ accessors for soft delete flows.
- **Controllers** map Domain → DTOs and orchestrate use-cases; no EF-specific casts in controllers.
- **React** uses small **hooks** per resource and **dumb components** that render data and raise intents.

---

## ▶️ Run locally

### Prereqs

- **.NET SDK 9.0+**
- **Node 18+** (or newer), **npm** (or yarn/pnpm)
- EF Core tools: `dotnet tool install --global dotnet-ef` (optional but handy)

### Launch full application

- **From the parent directory of the root**

```bash
cd TaskTide
npm run dev
```

### 1) Start the API

```bash
cd TaskTide.Api
dotnet restore
dotnet ef database update
dotnet run
```

- API default dev URL: **https://localhost:7043**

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
- Auth & multi-user support

---

## 📜 License

MIT © 2025 Nathan

---

## ❤️ Thanks

Built with **.NET 9**, **EF Core**, **React 19**, **Vite**, and **MUI 7**.
