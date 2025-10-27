// <copyright file="TaskItem.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Domain.Entities;

public sealed class TaskItem
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Title { get; private set; }

    public string? Description { get; private set; }

    public DateTime? DueUtc { get; private set; }

    public bool IsCompleted { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTimeOffset? DeletedUtc { get; private set; }

    public Guid ProjectId { get; private set; }

    public Project Project { get; private set; } = default!;

    public Guid OwnerId { get; private set; }

    public void MoveToProject(Guid projectId) => ProjectId = projectId;

    public TaskItem(string title, string? description = null, DateTime? dueUtc = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title required", nameof(title));
        }

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description!.Trim();
        DueUtc = dueUtc;
    }

    public void Rename(string title)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            Title = title.Trim();
        }
    }

    public void SetDescription(string? description) =>
        Description = string.IsNullOrWhiteSpace(description) ? null : description!.Trim();

    public void SetDue(DateTime? dueUtc) => DueUtc = dueUtc;

    public void Complete() => IsCompleted = true;

    public void Reopen() => IsCompleted = false;

    public void Update(string title, string? description, DateTime? dueUtc)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title required", nameof(title));
        }

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description!.Trim();
        DueUtc = dueUtc;
    }

    public void SoftDelete()
    {
        if (IsDeleted)
        {
            return;
        }

        IsDeleted = true;
        DeletedUtc = DateTimeOffset.UtcNow;
    }

    public void Restore()
    {
        if (!IsDeleted)
        {
            return;
        }

        IsDeleted = false;
        DeletedUtc = null;
    }

    public void SetOwner(Guid userId) => OwnerId = userId;
}
