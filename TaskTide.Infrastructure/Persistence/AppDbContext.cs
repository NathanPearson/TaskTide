// <copyright file="AppDbContext.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Infrastructure.Persistence;

using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using TaskTide.Domain.Entities;
using TaskTide.Infrastructure.Persistence.Configurations;

public sealed class AppDbContext : DbContext
{
    private readonly ICurrentUser currentUser;

    public AppDbContext(DbContextOptions<AppDbContext> opts, ICurrentUser currentUser)
        : base(opts)
    {
        this.currentUser = currentUser;
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email).IsUnique();

        modelBuilder.Entity<Project>()
            .HasQueryFilter(p => !p.IsDeleted && p.OwnerId == currentUser.Id);
        modelBuilder.Entity<TaskItem>()
            .HasQueryFilter(t => !t.IsDeleted && t.OwnerId == currentUser.Id);
    }
}
