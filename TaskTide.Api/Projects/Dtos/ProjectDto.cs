// <copyright file="ProjectDto.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Projects.Dtos;

public sealed record ProjectDto(Guid Id, string Name, string? Color, int TaskCount);
