// <copyright file="ITaskRepository.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Application.Abstractions;

using TaskTide.Domain.Entities;

public interface ITaskRepository
{
    Task<TaskItem?> GetAsync(Guid id, CancellationToken ct);

    Task<TaskItem?> GetIncludingDeletedAsync(Guid id, CancellationToken ct);

    Task<IReadOnlyList<TaskItem>> ListAsync(CancellationToken ct);

    Task AddAsync(TaskItem item, CancellationToken ct);

    Task UpdateAsync(TaskItem item, CancellationToken ct);

    Task DeleteAsync(Guid id, CancellationToken ct);

    Task RestoreAsync(Guid id, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct = default);

    Task<IReadOnlyList<TaskItem>> ListIncludingDeletedAsync(CancellationToken ct);
}
