// <copyright file="UpdateProjectRequest.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Projects.Dtos;

public sealed record UpdateProjectRequest(string Name, string? Color);
