using Timetable.Domain.Entities;

namespace Timetable.Application.Interfaces;

public interface IScheduleGenerator
{
    ScheduleGenerationResult Generate(
        IReadOnlyList<Lesson> lessons,
        IReadOnlyList<Group> groups,
        IReadOnlyList<Teacher> teachers,
        IReadOnlyList<Room> rooms,
        IReadOnlyList<TimeSlot> timeSlots);
}

public sealed record ScheduleGenerationResult(
    IReadOnlyList<ScheduleEntry> Entries,
    IReadOnlyList<int> UnplacedLessonIds,
    int PenaltyScore);