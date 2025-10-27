// <copyright file="EfUnitOfWork.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Infrastructure.Persistence;

using TaskTide.Application.Abstractions;

public sealed class EfUnitOfWork : IUnitOfWork
{
    private readonly AppDbContext db;

    public EfUnitOfWork(AppDbContext db)
    {
        this.db = db;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
