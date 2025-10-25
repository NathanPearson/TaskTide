// <copyright file="IClock.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Application.Abstractions;

public interface IClock
{
    DateTime UtcNow { get; }
}
