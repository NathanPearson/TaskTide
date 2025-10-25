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
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.DueUtc);

        builder.Property(x => x.IsCompleted)
            .IsRequired();
        builder.Property(x => x.ProjectId);

        builder.Property(t => t.IsDeleted).HasDefaultValue(false);

        builder.HasIndex(x => new { x.IsCompleted, x.DueUtc });
    }
}
