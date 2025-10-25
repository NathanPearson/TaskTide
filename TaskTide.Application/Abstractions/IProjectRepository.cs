// <copyright file="IProjectRepository.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Application.Abstractions;

using TaskTide.Domain.Entities;

public interface IProjectRepository
{
    Task<Project?> GetAsync(Guid id, CancellationToken ct);

    Task<IReadOnlyList<Project>> ListAsync(CancellationToken ct);

    Task AddAsync(Project project, CancellationToken ct);

    Task UpdateAsync(Project project, CancellationToken ct);

    Task DeleteAsync(Guid id, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct = default);

    Task<Project?> GetIncludingDeletedAsync(Guid id, CancellationToken ct);

    Task<IReadOnlyList<Project>> ListIncludingDeletedAsync(CancellationToken ct);
}
