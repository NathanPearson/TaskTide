// <copyright file="UnitOfWorkActionFilter.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Infrastructure;

using Microsoft.AspNetCore.Mvc.Filters;
using TaskTide.Application.Abstractions;

public sealed class UnitOfWorkActionFilter : IAsyncActionFilter
{
    private readonly IUnitOfWork uow;

    public UnitOfWorkActionFilter(IUnitOfWork uow)
    {
        this.uow = uow;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // run the action
        var executed = await next();

        // only commit if no exception
        if (executed.Exception is null)
        {
            await uow.SaveChangesAsync(context.HttpContext.RequestAborted);
        }
    }
}
