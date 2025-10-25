// <copyright file="DependencyInjection.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskTide.Application.Abstractions;
using TaskTide.Infrastructure.Persistence;
using TaskTide.Infrastructure.Time;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // EF Core InMemory provider
        _ = services.AddDbContext<AppDbContext>(opt =>
        {
            _ = opt.UseInMemoryDatabase("TaskTideDb");
        });
        _ = services.AddScoped<ITaskRepository, EfTaskRepository>();
        _ = services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        _ = services.AddSingleton<IClock, SystemClock>();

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

        if (!await db.Tasks.AnyAsync(ct))
        {
            db.Tasks.AddRange(
                new Domain.Entities.TaskItem("Try TaskTide", "Create your first task", DateTime.UtcNow.AddDays(1)),
                new Domain.Entities.TaskItem("Wire UI to API", null, DateTime.UtcNow.AddDays(2)),
                new Domain.Entities.TaskItem("Polish validation", "Both client and server", null)
            );

            _ = await db.SaveChangesAsync(ct);
        }
    }
}
