// <copyright file="IUnitOfWork.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
namespace TaskTide.Application.Abstractions;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
