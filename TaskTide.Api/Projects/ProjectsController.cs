// <copyright file="ProjectsController.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Projects;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTide.Api.Projects.Dtos;
using TaskTide.Application.Abstractions;
using TaskTide.Domain.Entities;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProjectsController : ControllerBase
{
    private readonly IProjectRepository repo;
    private readonly ICurrentUser currentUser;

    public ProjectsController(IProjectRepository repo, ICurrentUser currentUser)
    {
        this.repo = repo;
        this.currentUser = currentUser;
    }

    // GET /api/projects
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> List(CancellationToken ct)
    {
        var items = await repo.ListAsync(ct);
        return Ok(items.Select(p => new ProjectDto(p.Id, p.Name, p.Color, p.Tasks.Count)));
    }

    // GET /api/projects/{id}
    [HttpGet("{id:guid}", Name = "GetProjectById")]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectDto>> Get(Guid id, CancellationToken ct)
    {
        var p = await repo.GetAsync(id, ct);
        if (p is null)
        {
            return NotFound();
        }

        return Ok(new ProjectDto(p.Id, p.Name, p.Color, p.Tasks.Count));
    }

    // POST /api/projects
    [HttpPost]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ProjectDto>> Create([FromBody] CreateProjectRequest req, CancellationToken ct)
    {
        var p = new Project(req.Name, req.Color);
        p.SetOwner(currentUser.Id);
        await repo.AddAsync(p, ct);
        await repo.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id = p.Id }, new ProjectDto(p.Id, p.Name, p.Color, 0));
    }

    // PUT /api/projects/{id}
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectRequest req, CancellationToken ct)
    {
        var p = await repo.GetAsync(id, ct);
        if (p is null)
        {
            return NotFound();
        }

        p.Rename(req.Name);
        p.SetColor(req.Color);
        await repo.UpdateAsync(p, ct);
        await repo.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/projects/{id}
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SoftDelete(Guid id, CancellationToken ct)
    {
        await repo.DeleteAsync(id, ct);
        await repo.SaveChangesAsync(ct);
        return NoContent();
    }

    // POST /api/projects/{id}/restore
    [HttpPost("{id:guid}/restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Restore(Guid id, CancellationToken ct)
    {
        var p = await repo.GetIncludingDeletedAsync(id, ct);
        if (p is null)
        {
            return NotFound();
        }

        p.Restore();
        await repo.UpdateAsync(p, ct);
        await repo.SaveChangesAsync(ct);
        return NoContent();
    }

    // GET /api/projects/deleted
    [HttpGet("deleted")]
    [ProducesResponseType(typeof(IEnumerable<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListDeleted(CancellationToken ct)
    {
        var all = await repo.ListIncludingDeletedAsync(ct);
        var deleted = all.Where(p => p.IsDeleted)
                        .Select(p => new ProjectDto(p.Id, p.Name, p.Color, p.Tasks.Count));
        return Ok(deleted);
    }
}
