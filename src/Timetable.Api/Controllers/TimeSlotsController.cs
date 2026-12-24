using Microsoft.AspNetCore.Mvc;
using Timetable.Application.Interfaces;
using Timetable.Domain.Entities;

namespace Timetable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimeSlotsController(ITimetableRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TimeSlot>>> GetAll(CancellationToken cancellationToken)
    {
        var slots = await repository.GetTimeSlotsAsync(cancellationToken);
        return Ok(slots);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TimeSlot>> GetById(int id, CancellationToken cancellationToken)
    {
        var slot = await repository.GetTimeSlotByIdAsync(id, cancellationToken);
        if (slot is null)
            return NotFound();

        return Ok(slot);
    }

    [HttpPost]
    public async Task<ActionResult<TimeSlot>> Create([FromBody] CreateTimeSlotRequest request, CancellationToken cancellationToken)
    {
        var slot = new TimeSlot(0, request.DayOfWeek, request.PeriodNumber, request.StartTime, request.EndTime);
        var created = await repository.AddTimeSlotAsync(slot, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTimeSlotRequest request, CancellationToken cancellationToken)
    {
        var slot = new TimeSlot(id, request.DayOfWeek, request.PeriodNumber, request.StartTime, request.EndTime);
        var updated = await repository.UpdateTimeSlotAsync(slot, cancellationToken);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteTimeSlotAsync(id, cancellationToken);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

public sealed record CreateTimeSlotRequest(int DayOfWeek, int PeriodNumber, TimeOnly StartTime, TimeOnly EndTime);
public sealed record UpdateTimeSlotRequest(int DayOfWeek, int PeriodNumber, TimeOnly StartTime, TimeOnly EndTime);