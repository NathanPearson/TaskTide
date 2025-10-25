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

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskItem"/> class.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="description"></param>
    /// <param name="dueUtc"></param>
    public TaskItem(string title, string? description = null, DateTime? dueUtc = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title required", nameof(title));
        }

        this.Title = title.Trim();
        this.Description = string.IsNullOrWhiteSpace(description) ? null : description!.Trim();
        this.DueUtc = dueUtc;
    }

    public void Rename(string title)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            this.Title = title.Trim();
        }
    }

    public void SetDescription(string? description) =>
        this.Description = string.IsNullOrWhiteSpace(description) ? null : description!.Trim();

    public void SetDue(DateTime? dueUtc) => this.DueUtc = dueUtc;

    public void Complete() => this.IsCompleted = true;

    public void Reopen() => this.IsCompleted = false;
}
