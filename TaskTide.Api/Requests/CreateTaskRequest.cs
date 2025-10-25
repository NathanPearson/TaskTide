// <copyright file="CreateTaskRequest.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Requests;

public sealed record CreateTaskRequest(string Title, string? Description, DateTime? DueUtc);
