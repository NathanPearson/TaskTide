// <copyright file="CreateProjectRequest.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Projects.Dtos;

public sealed record CreateProjectRequest(string Name, string? Color);
