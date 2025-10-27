// <copyright file="EfUserRepository.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using TaskTide.Application.Abstractions;
using TaskTide.Domain.Entities;

public sealed class EfUserRepository(AppDbContext db) : IUserRepository
{
    private readonly AppDbContext db = db;

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task AddAsync(User user, CancellationToken ct)
    {
        db.Users.Add(user);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
