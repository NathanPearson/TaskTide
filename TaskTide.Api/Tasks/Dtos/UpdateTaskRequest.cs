// <copyright file="UpdateTaskRequest.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Tasks.Dtos;

public sealed record UpdateTaskRequest(string Title, string? Description, DateTime? DueUtc);
