// <copyright file="DependencyInjection.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Infrastructure;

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
        if (!await db.Projects.AnyAsync(ct))
        {
            var inbox = new Project("Inbox", "#3f51b5");
            db.Projects.Add(inbox);
            await db.SaveChangesAsync(ct);

            db.Tasks.AddRange(
                new TaskItem("Try TaskTide", "Create your first task", DateTime.UtcNow.AddDays(1)) { /* set FK */ }
                    .WithProject(inbox.Id),
                new TaskItem("Wire UI to API", null, DateTime.UtcNow.AddDays(2))
                    .WithProject(inbox.Id),
                new TaskItem("Polish validation", "Both client and server", null)
                    .WithProject(inbox.Id));

            await db.SaveChangesAsync(ct);
        }
    }

    // Small helper to keep seeding tidy; alternatively call MoveToProject directly.
    private static TaskItem WithProject(this TaskItem item, Guid projectId)
    {
        item.MoveToProject(projectId);
        return item;
    }
}
