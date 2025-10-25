// <copyright file="TaskItemConfiguration.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskTide.Domain.Entities;

public sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        _ = builder.Property(x => x.Description)
            .HasMaxLength(2000);

        _ = builder.Property(x => x.DueUtc);

        _ = builder.Property(x => x.IsCompleted)
            .IsRequired();

        // Example index (helps later when SQL-backed)
        _ = builder.HasIndex(x => new { x.IsCompleted, x.DueUtc });
    }
}
