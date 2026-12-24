using Microsoft.AspNetCore.Mvc;
using Timetable.Application.Interfaces;
using Timetable.Domain.Entities;

namespace Timetable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController(ITimetableRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Room>>> GetAll(CancellationToken cancellationToken)
    {
        var rooms = await repository.GetRoomsAsync(cancellationToken);
        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Room>> GetById(int id, CancellationToken cancellationToken)
    {
        var room = await repository.GetRoomByIdAsync(id, cancellationToken);
        if (room is null)
            return NotFound();

        return Ok(room);
    }

    [HttpPost]
    public async Task<ActionResult<Room>> Create([FromBody] CreateRoomRequest request, CancellationToken cancellationToken)
    {
        var room = new Room(0, request.Number, request.Capacity, request.RoomType);
        var created = await repository.AddRoomAsync(room, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoomRequest request, CancellationToken cancellationToken)
    {
        var room = new Room(id, request.Number, request.Capacity, request.RoomType);
        var updated = await repository.UpdateRoomAsync(room, cancellationToken);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteRoomAsync(id, cancellationToken);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

public sealed record CreateRoomRequest(string Number, int Capacity, string? RoomType = null);
public sealed record UpdateRoomRequest(string Number, int Capacity, string? RoomType = null);