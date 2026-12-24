using Microsoft.AspNetCore.Mvc;
using Timetable.Application.Interfaces;
using Timetable.Domain.Entities;

namespace Timetable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LessonsController(ITimetableRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Lesson>>> GetAll(CancellationToken cancellationToken)
    {
        var lessons = await repository.GetLessonsAsync(cancellationToken);
        return Ok(lessons);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Lesson>> GetById(int id, CancellationToken cancellationToken)
    {
        var lesson = await repository.GetLessonByIdAsync(id, cancellationToken);
        if (lesson is null)
            return NotFound();

        return Ok(lesson);
    }

    [HttpPost]
    public async Task<ActionResult<Lesson>> Create([FromBody] CreateLessonRequest request, CancellationToken cancellationToken)
    {
        var lesson = new Lesson(
            0,
            request.Subject,
            request.GroupId,
            request.TeacherId,
            request.LessonsPerWeek,
            request.RequiredRoomType);

        var created = await repository.AddLessonAsync(lesson, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLessonRequest request, CancellationToken cancellationToken)
    {
        var lesson = new Lesson(
            id,
            request.Subject,
            request.GroupId,
            request.TeacherId,
            request.LessonsPerWeek,
            request.RequiredRoomType);

        var updated = await repository.UpdateLessonAsync(lesson, cancellationToken);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteLessonAsync(id, cancellationToken);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

public sealed record CreateLessonRequest(
    string Subject,
    int GroupId,
    int TeacherId,
    int LessonsPerWeek,
    string? RequiredRoomType = null);

public sealed record UpdateLessonRequest(
    string Subject,
    int GroupId,
    int TeacherId,
    int LessonsPerWeek,
    string? RequiredRoomType = null);