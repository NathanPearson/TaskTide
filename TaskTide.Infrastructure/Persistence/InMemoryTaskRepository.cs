// <copyright file="InMemoryTaskRepository.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Infrastructure.Persistence;

using System.Collections.Concurrent;
using TaskTide.Application.Abstractions;
using TaskTide.Domain.Entities;

public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _store = new();

    public Task AddAsync(TaskItem item, CancellationToken ct)
    {
        this._store[item.Id] = item;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct)
    {
        this._store.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    public Task<TaskItem?> GetAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(this._store.TryGetValue(id, out var item) ? item : null);

    public Task<IReadOnlyList<TaskItem>> ListAsync(CancellationToken ct) =>
        Task.FromResult((IReadOnlyList<TaskItem>)this._store.Values
            .OrderBy(t => t.IsCompleted)
            .ThenBy(t => t.DueUtc ?? DateTime.MaxValue)
            .ThenBy(t => t.Title)
            .ToList());

    public Task UpdateAsync(TaskItem item, CancellationToken ct)
    {
        this._store[item.Id] = item;
        return Task.CompletedTask;
    }
}
