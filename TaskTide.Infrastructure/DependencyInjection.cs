// <copyright file="DependencyInjection.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Infrastructure;

using Microsoft.Extensions.DependencyInjection;
using TaskTide.Application.Abstractions;
using TaskTide.Infrastructure.Persistence;

/// <summary>
/// Extension methods to register Infrastructure services (persistence, adapters, etc.).
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers Infrastructure services into the provided <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services">The DI service collection.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
        return services;
    }
}
