// <copyright file="EfTaskRepository.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using TaskTide.Application.Abstractions;
using TaskTide.Domain.Entities;

public sealed class EfTaskRepository : ITaskRepository
{
    private readonly AppDbContext db;

    public EfTaskRepository(AppDbContext db) => this.db = db;

    public async Task AddAsync(TaskItem item, CancellationToken ct = default)
        => await db.Tasks.AddAsync(item, ct);

    public Task UpdateAsync(TaskItem item, CancellationToken ct = default)
    {
        _ = db.Tasks.Update(item);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (entity is not null) _ = db.Tasks.Remove(entity);
    }

    public Task<TaskItem?> GetAsync(Guid id, CancellationToken ct = default)
        => db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct)!;

    public async Task<IReadOnlyList<TaskItem>> ListAsync(CancellationToken ct = default)
        => await db.Tasks.AsNoTracking()
            .OrderBy(t => t.IsCompleted)
            .ThenBy(t => t.DueUtc ?? DateTime.MaxValue)
            .ThenBy(t => t.Title)
            .ToListAsync(ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => db.SaveChangesAsync(ct);
}
