using Timetable.Application.Interfaces;

namespace Timetable.Application.Services;

public sealed class TimetableService
{
    private readonly ITimetableRepository _repository;
    private readonly IScheduleGenerator _generator;

    public TimetableService(
        ITimetableRepository repository,
        IScheduleGenerator generator)
    {
        _repository = repository;
        _generator = generator;
    }

    public async Task<ScheduleGenerationResult> GenerateAndSaveAsync(
        CancellationToken cancellationToken = default)
    {
        var groups = await _repository.GetGroupsAsync(cancellationToken);
        var teachers = await _repository.GetTeachersAsync(cancellationToken);
        var rooms = await _repository.GetRoomsAsync(cancellationToken);
        var timeSlots = await _repository.GetTimeSlotsAsync(cancellationToken);
        var lessons = await _repository.GetLessonsAsync(cancellationToken);

        var result = _generator.Generate(lessons, groups, teachers, rooms, timeSlots);

        await _repository.SaveScheduleEntriesAsync(result.Entries, cancellationToken);

        return result;
    }
}