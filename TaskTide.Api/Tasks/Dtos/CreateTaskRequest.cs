// <copyright file="CreateTaskRequest.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Tasks.Dtos;

public sealed record CreateTaskRequest(string Title, string? Description, DateTime? DueUtc, Guid ProjectId);
