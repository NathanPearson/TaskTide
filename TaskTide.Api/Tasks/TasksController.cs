// <copyright file="TasksController.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Tasks;

using Microsoft.AspNetCore.Mvc;
using TaskTide.Api.Tasks.Dtos;
using TaskTide.Application.Abstractions;
using TaskTide.Domain.Entities;

[ApiController]
[Route("api/[controller]")]
public sealed class TasksController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromServices] ITaskRepository repo, CancellationToken ct)
    {
        var items = await repo.ListAsync(ct);
        return this.Ok(items.Select(TaskItemDto.FromDomain));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromServices] ITaskRepository repo,
        [FromBody] CreateTaskRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
        {
            this.ModelState.AddModelError(nameof(req.Title), "Title is required");
            return this.ValidationProblem(this.ModelState);
        }

        var item = new TaskItem(req.Title, req.Description, req.DueUtc);
        await repo.AddAsync(item, ct);

        var dto = TaskItemDto.FromDomain(item);
        return this.CreatedAtAction(nameof(this.GetById), new { id = item.Id }, dto);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, [FromServices] ITaskRepository repo, CancellationToken ct)
    {
        var item = await repo.GetAsync(id, ct);
        return item is null ? this.NotFound() : this.Ok(TaskItemDto.FromDomain(item));
    }

    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Complete(Guid id, [FromServices] ITaskRepository repo, CancellationToken ct)
    {
        var item = await repo.GetAsync(id, ct);
        if (item is null)
        {
            return this.NotFound();
        }

        item.Complete();
        await repo.UpdateAsync(item, ct);
        return this.NoContent();
    }
}
