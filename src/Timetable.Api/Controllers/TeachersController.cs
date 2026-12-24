using Microsoft.AspNetCore.Mvc;
using Timetable.Application.Interfaces;
using Timetable.Domain.Entities;

namespace Timetable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachersController(ITimetableRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Teacher>>> GetAll(CancellationToken cancellationToken)
    {
        var teachers = await repository.GetTeachersAsync(cancellationToken);
        return Ok(teachers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Teacher>> GetById(int id, CancellationToken cancellationToken)
    {
        var teacher = await repository.GetTeacherByIdAsync(id, cancellationToken);
        if (teacher is null)
            return NotFound();

        return Ok(teacher);
    }

    [HttpPost]
    public async Task<ActionResult<Teacher>> Create([FromBody] CreateTeacherRequest request, CancellationToken cancellationToken)
    {
        var teacher = new Teacher(0, request.Name, request.UnavailableSlotIds);
        var created = await repository.AddTeacherAsync(teacher, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTeacherRequest request, CancellationToken cancellationToken)
    {
        var teacher = new Teacher(id, request.Name, request.UnavailableSlotIds);
        var updated = await repository.UpdateTeacherAsync(teacher, cancellationToken);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteTeacherAsync(id, cancellationToken);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

public sealed record CreateTeacherRequest(string Name, IReadOnlyList<int>? UnavailableSlotIds = null);
public sealed record UpdateTeacherRequest(string Name, IReadOnlyList<int>? UnavailableSlotIds = null);