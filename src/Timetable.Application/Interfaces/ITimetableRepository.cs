using Timetable.Domain.Entities;

namespace Timetable.Application.Interfaces;

public interface ITimetableRepository
{
    Task<IReadOnlyList<Group>> GetGroupsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Teacher>> GetTeachersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Room>> GetRoomsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TimeSlot>> GetTimeSlotsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Lesson>> GetLessonsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ScheduleEntry>> GetScheduleEntriesAsync(CancellationToken cancellationToken = default);

    Task SaveScheduleEntriesAsync(
        IEnumerable<ScheduleEntry> entries,
        CancellationToken cancellationToken = default);
}