// <copyright file="DependencyInjection.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Infrastructure;

using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskTide.Application.Abstractions;
using TaskTide.Domain.Entities;
using TaskTide.Infrastructure.Persistence;
using TaskTide.Infrastructure.Time;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // EF Core InMemory provider
        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseInMemoryDatabase("TaskTideDb");
        });
        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddScoped<ITaskRepository, EfTaskRepository>();
        services.AddScoped<IProjectRepository, EfProjectRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        services.AddSingleton<IClock, SystemClock>();

        return services;
    }

    /// <summary>
    /// Helper to seed some dev data.
    /// </summary>
    public static async Task InitializeAndSeedAsync(this IServiceProvider sp, CancellationToken ct = default)
    {
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // For real databases later:
        // await db.Database.MigrateAsync(ct);
        var u1 = await db.Users.FirstOrDefaultAsync(u => u.Email == "alice@tasktide.local", ct);
        if (u1 is null)
        {
            u1 = new User("alice@tasktide.local");
            u1.SetPasswordHash(BCrypt.HashPassword("alice123"));
            db.Users.Add(u1);
        }

        var u2 = await db.Users.FirstOrDefaultAsync(u => u.Email == "bob@tasktide.local", ct);
        if (u2 is null)
        {
            u2 = new User("bob@tasktide.local");
            u2.SetPasswordHash(BCrypt.HashPassword("bob123"));
            db.Users.Add(u2);
        }

        await db.SaveChangesAsync(ct);

        if (!await db.Projects.AnyAsync(ct))
        {
            var inboxAlice = new Project("Inbox (Alice)", "#3f51b5");
            inboxAlice.SetOwner(u1.Id);
            db.Projects.Add(inboxAlice);
            await db.SaveChangesAsync(ct);

            db.Tasks.AddRange(
                new TaskItem("Try TaskTide", "Create your first task", DateTime.UtcNow.AddDays(1))
                    .WithProject(inboxAlice.Id).OwnedBy(u1.Id),
                new TaskItem("Wire UI to API", null, DateTime.UtcNow.AddDays(2))
                    .WithProject(inboxAlice.Id).OwnedBy(u1.Id),
                new TaskItem("Polish validation", "Both client and server", null)
                    .WithProject(inboxAlice.Id).OwnedBy(u1.Id));

            var inboxBob = new Project("Inbox (Bob)", "#009688");
            inboxBob.SetOwner(u2.Id);
            db.Projects.Add(inboxBob);
            await db.SaveChangesAsync(ct);

            db.Tasks.AddRange(
                new TaskItem("Review PRs", null, DateTime.UtcNow.AddDays(1))
                    .WithProject(inboxBob.Id).OwnedBy(u2.Id),
                new TaskItem("Plan sprint", null, null)
                    .WithProject(inboxBob.Id).OwnedBy(u2.Id));
            await db.SaveChangesAsync(ct);

            var workAlice = new Project("Work (Alice)", "#ff9800");
            workAlice.SetOwner(u1.Id);
            db.Projects.Add(workAlice);
            await db.SaveChangesAsync(ct);

            var finishedReport = new TaskItem("Finish report", "Complete the quarterly report", DateTime.UtcNow.AddDays(3))
                .WithProject(workAlice.Id).OwnedBy(u1.Id);
            finishedReport.Complete();
            db.Tasks.Add(finishedReport);

            var personalAlice = new Project("Personal (Alice)", "#e91e63");
            personalAlice.SetOwner(u1.Id);
            db.Projects.Add(personalAlice);
            await db.SaveChangesAsync(ct);

            var grocery = new TaskItem("Buy groceries", null, null)
                .WithProject(personalAlice.Id).OwnedBy(u1.Id);
            grocery.Complete();
            db.Tasks.Add(grocery);

            var workBob = new Project("Work (Bob)", "#795548");
            workBob.SetOwner(u2.Id);
            db.Projects.Add(workBob);
            await db.SaveChangesAsync(ct);

            var bobTask = new TaskItem("Fix bug in API", null, DateTime.UtcNow.AddDays(2))
                .WithProject(workBob.Id).OwnedBy(u2.Id);
            bobTask.Complete();
            db.Tasks.Add(bobTask);

            await db.SaveChangesAsync(ct);

            var deletedProjectAlice = new Project("Archived (Alice)", "#757575");
            deletedProjectAlice.SetOwner(u1.Id);
            deletedProjectAlice.SoftDelete();
            db.Projects.Add(deletedProjectAlice);

            var deletedTaskAlice = new TaskItem("Old task (deleted)", "This task was deleted", null)
                .WithProject(deletedProjectAlice.Id).OwnedBy(u1.Id);
            deletedTaskAlice.SoftDelete();
            db.Tasks.Add(deletedTaskAlice);

            var deletedProjectBob = new Project("Archived (Bob)", "#666666");
            deletedProjectBob.SetOwner(u2.Id);
            deletedProjectBob.SoftDelete();
            db.Projects.Add(deletedProjectBob);

            var deletedTaskBob = new TaskItem("Old task (deleted)", null, null)
                .WithProject(deletedProjectBob.Id).OwnedBy(u2.Id);
            deletedTaskBob.SoftDelete();
            db.Tasks.Add(deletedTaskBob);

            await db.SaveChangesAsync(ct);
        }
    }

    // Helpers
    private static TaskItem WithProject(this TaskItem item, Guid projectId)
    {
        item.MoveToProject(projectId);
        return item;
    }

    private static TaskItem OwnedBy(this TaskItem item, Guid ownerId)
    {
        item.SetOwner(ownerId);
        return item;
    }
}
