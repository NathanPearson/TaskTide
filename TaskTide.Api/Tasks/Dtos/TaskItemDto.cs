// <copyright file="TaskItemDto.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Tasks.Dtos;

using TaskTide.Domain.Entities;

public sealed record TaskItemDto(Guid Id, string Title, string? Description, DateTime? DueUtc, bool IsCompleted, Guid ProjectId)
{
    public static TaskItemDto FromDomain(TaskItem x) =>
        new(x.Id, x.Title, x.Description, x.DueUtc, x.IsCompleted, x.ProjectId);
}
