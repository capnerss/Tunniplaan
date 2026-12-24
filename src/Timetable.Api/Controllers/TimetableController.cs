using Microsoft.AspNetCore.Mvc;
using Timetable.Application.Interfaces;
using Timetable.Application.Services;

namespace Timetable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimetableController : ControllerBase
{
    private readonly TimetableService _timetableService;
    private readonly ITimetableRepository _repository;

    public TimetableController(
        TimetableService timetableService,
        ITimetableRepository repository)
    {
        _timetableService = timetableService;
        _repository = repository;
    }

    /// <summary>
    /// Generates a new timetable using the configured scheduler and saves it to the database.
    /// </summary>
    [HttpPost("generate")]
    [ProducesResponseType(typeof(ScheduleGenerationResult), StatusCodes.Status200OK)]
    public async Task<ActionResult<ScheduleGenerationResult>> Generate(CancellationToken cancellationToken)
    {
        var result = await _timetableService.GenerateAndSaveAsync(cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns the currently saved schedule entries.
    /// </summary>
    [HttpGet("entries")]
    public async Task<IActionResult> GetEntries(CancellationToken cancellationToken)
    {
        var entries = await _repository.GetScheduleEntriesAsync(cancellationToken);
        return Ok(entries);
    }
}