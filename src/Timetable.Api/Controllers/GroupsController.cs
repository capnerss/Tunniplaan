using Microsoft.AspNetCore.Mvc;
using Timetable.Application.Interfaces;
using Timetable.Domain.Entities;

namespace Timetable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController(ITimetableRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Group>>> GetAll(CancellationToken cancellationToken)
    {
        var groups = await repository.GetGroupsAsync(cancellationToken);
        return Ok(groups);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Group>> GetById(int id, CancellationToken cancellationToken)
    {
        var group = await repository.GetGroupByIdAsync(id, cancellationToken);
        if (group is null)
            return NotFound();

        return Ok(group);
    }

    [HttpPost]
    public async Task<ActionResult<Group>> Create([FromBody] CreateGroupRequest request, CancellationToken cancellationToken)
    {
        var group = new Group(0, request.Name, request.StudentCount);
        var created = await repository.AddGroupAsync(group, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGroupRequest request, CancellationToken cancellationToken)
    {
        var group = new Group(id, request.Name, request.StudentCount);
        var updated = await repository.UpdateGroupAsync(group, cancellationToken);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteGroupAsync(id, cancellationToken);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

public sealed record CreateGroupRequest(string Name, int? StudentCount);
public sealed record UpdateGroupRequest(string Name, int? StudentCount);