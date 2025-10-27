// <copyright file="Project.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Domain.Entities;

public sealed class Project
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Name { get; private set; }

    public string? Color { get; private set; }

    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;

    public bool IsDeleted { get; private set; }

    private readonly List<TaskItem> tasks = new();

    public IReadOnlyList<TaskItem> Tasks => tasks;

    public Guid OwnerId { get; private set; }

    public Project(string name, string? color = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name required", nameof(name));
        }

        Name = name.Trim();
        Color = string.IsNullOrWhiteSpace(color) ? null : color.Trim();
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name required", nameof(name));
        }

        Name = name.Trim();
    }

    public void SetColor(string? color) => Color = string.IsNullOrWhiteSpace(color) ? null : color.Trim();

    public void SoftDelete() => IsDeleted = true;

    public void Restore() => IsDeleted = false;

    public void SetOwner(Guid userId) => OwnerId = userId;
}
