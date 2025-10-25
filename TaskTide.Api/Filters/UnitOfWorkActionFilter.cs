// <copyright file="UnitOfWorkActionFilter.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Infrastructure;

using Microsoft.AspNetCore.Mvc.Filters;
using TaskTide.Application.Abstractions;

public sealed class UnitOfWorkActionFilter : IAsyncActionFilter
{
    private readonly IUnitOfWork uow;
    public UnitOfWorkActionFilter(IUnitOfWork uow) => this.uow = uow;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executed = await next();         // run the action
        if (executed.Exception is null) // only commit if no exception
        {
            _ = await uow.SaveChangesAsync(context.HttpContext.RequestAborted);
        }
    }
}
