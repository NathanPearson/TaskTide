// <copyright file="EfProjectRepository.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using TaskTide.Application.Abstractions;
using TaskTide.Domain.Entities;

public sealed class EfProjectRepository : IProjectRepository
{
    private readonly AppDbContext db;

    public EfProjectRepository(AppDbContext db)
    {
        this.db = db;
    }

    public Task<Project?> GetAsync(Guid id, CancellationToken ct) =>
        db.Projects.Include(p => p.Tasks).FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Project>> ListAsync(CancellationToken ct) =>
        await db.Projects.Include(p => p.Tasks).OrderBy(p => p.Name).ToListAsync(ct);

    public Task AddAsync(Project project, CancellationToken ct)
    {
        db.Add(project);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Project project, CancellationToken ct)
    {
        db.Update(project);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await db.Projects.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is not null)
        {
            entity.SoftDelete();
            db.Update(entity);
        }
    }

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);

    public Task<Project?> GetIncludingDeletedAsync(Guid id, CancellationToken ct) =>
     db.Projects.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Project>> ListIncludingDeletedAsync(CancellationToken ct)
    {
        var list = await db.Projects
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync(ct);

        return list;
    }
}
