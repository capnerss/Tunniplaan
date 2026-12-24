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

    Task<Group?> GetGroupByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Group> AddGroupAsync(Group group, CancellationToken cancellationToken = default);
    Task<bool> UpdateGroupAsync(Group group, CancellationToken cancellationToken = default);
    Task<bool> DeleteGroupAsync(int id, CancellationToken cancellationToken = default);

    Task<Teacher?> GetTeacherByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Teacher> AddTeacherAsync(Teacher teacher, CancellationToken cancellationToken = default);
    Task<bool> UpdateTeacherAsync(Teacher teacher, CancellationToken cancellationToken = default);
    Task<bool> DeleteTeacherAsync(int id, CancellationToken cancellationToken = default);

    Task<Room?> GetRoomByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Room> AddRoomAsync(Room room, CancellationToken cancellationToken = default);
    Task<bool> UpdateRoomAsync(Room room, CancellationToken cancellationToken = default);
    Task<bool> DeleteRoomAsync(int id, CancellationToken cancellationToken = default);

    Task<TimeSlot?> GetTimeSlotByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TimeSlot> AddTimeSlotAsync(TimeSlot timeSlot, CancellationToken cancellationToken = default);
    Task<bool> UpdateTimeSlotAsync(TimeSlot timeSlot, CancellationToken cancellationToken = default);
    Task<bool> DeleteTimeSlotAsync(int id, CancellationToken cancellationToken = default);

    Task<Lesson?> GetLessonByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Lesson> AddLessonAsync(Lesson lesson, CancellationToken cancellationToken = default);
    Task<bool> UpdateLessonAsync(Lesson lesson, CancellationToken cancellationToken = default);
    Task<bool> DeleteLessonAsync(int id, CancellationToken cancellationToken = default);

    Task SaveScheduleEntriesAsync(
        IEnumerable<ScheduleEntry> entries,
        CancellationToken cancellationToken = default);
}