// <copyright file="TasksController.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTide.Api.Tasks.Dtos;
using TaskTide.Application.Abstractions;
using TaskTide.Domain.Entities;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class TasksController : ControllerBase
{
    // GET /api/tasks?projectId={guid}
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromServices] ITaskRepository repo,
        [FromQuery] Guid? projectId,
        CancellationToken ct)
    {
        var items = await repo.ListAsync(ct);

        if (projectId is not null && projectId != Guid.Empty)
        {
            items = items.Where(t => t.ProjectId == projectId.Value).ToList();
        }

        return Ok(items.Select(TaskItemDto.FromDomain));
    }

    // POST /api/tasks
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromServices] ITaskRepository repo,
        [FromServices] ICurrentUser user,
        [FromBody] CreateTaskRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
        {
            ModelState.AddModelError(nameof(req.Title), "Title is required");
        }

        if (req.ProjectId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(req.ProjectId), "ProjectId is required");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var item = new TaskItem(req.Title, req.Description, req.DueUtc);
        item.SetOwner(user.Id);
        item.MoveToProject(req.ProjectId);
        await repo.AddAsync(item, ct);
        await repo.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, TaskItemDto.FromDomain(item));
    }

    // GET /api/tasks/{id}
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, [FromServices] ITaskRepository repo, CancellationToken ct)
    {
        var item = await repo.GetAsync(id, ct);
        return item is null ? NotFound() : Ok(TaskItemDto.FromDomain(item));
    }

    // POST /api/tasks/{id}/complete
    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Complete(Guid id, [FromServices] ITaskRepository repo, CancellationToken ct)
    {
        var item = await repo.GetAsync(id, ct);
        if (item is null)
        {
            return NotFound();
        }

        item.Complete();
        await repo.UpdateAsync(item, ct);
        await repo.SaveChangesAsync(ct);

        return NoContent();
    }

    // DELETE /api/tasks/{id}
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SoftDelete(Guid id, [FromServices] ITaskRepository repo, CancellationToken ct)
    {
        await repo.DeleteAsync(id, ct);
        await repo.SaveChangesAsync(ct);
        return NoContent();
    }

    // POST /api/tasks/{id}/restore
    [HttpPost("{id:guid}/restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Restore(
        Guid id,
        [FromServices] ITaskRepository repo,
        CancellationToken ct)
    {
        var item = await repo.GetIncludingDeletedAsync(id, ct);
        if (item is null)
        {
            return NotFound();
        }

        item.Restore();
        await repo.UpdateAsync(item, ct);
        await repo.SaveChangesAsync(ct);
        return NoContent();
    }

    // POST /api/tasks/{id}/move
    [HttpPost("{id:guid}/move")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Move(
        Guid id,
        [FromBody] MoveTaskRequest req,
        [FromServices] ITaskRepository taskRepo,
        [FromServices] IProjectRepository projectRepo,
        CancellationToken ct)
    {
        if (req.ProjectId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(req.ProjectId), "ProjectId is required.");
            return ValidationProblem(ModelState);
        }

        var task = await taskRepo.GetAsync(id, ct);
        if (task is null)
        {
            return NotFound();
        }

        var project = await projectRepo.GetAsync(req.ProjectId, ct);
        if (project is null)
        {
            ModelState.AddModelError(nameof(req.ProjectId), "Target project not found.");
            return ValidationProblem(ModelState);
        }

        task.MoveToProject(req.ProjectId);
        await taskRepo.UpdateAsync(task, ct);
        await taskRepo.SaveChangesAsync(ct);
        return NoContent();
    }

    // GET /api/tasks/deleted
    [HttpGet("deleted")]
    [ProducesResponseType(typeof(IEnumerable<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListDeleted(
        [FromServices] ITaskRepository repo,
        CancellationToken ct)
    {
        var items = await repo.ListIncludingDeletedAsync(ct);
        var deleted = items.Where(t => t.IsDeleted).Select(TaskItemDto.FromDomain);
        return Ok(deleted);
    }
}
