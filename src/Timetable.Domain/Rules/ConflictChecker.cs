using Timetable.Domain.Entities;

namespace Timetable.Domain.Rules;

public static class ConflictChecker
{
    /// <summary>
    /// Checks all hard constraints for placing a lesson in a specific time slot and room
    /// against the existing schedule entries. Returns a list of violation messages (empty = valid).
    /// </summary>
    public static IReadOnlyList<string> CheckEntryConflicts(
        Lesson lesson,
        int timeSlotId,
        Room room,
        Group group,
        Teacher teacher,
        IEnumerable<ScheduleEntry> existingEntries,
        IReadOnlyDictionary<int, Lesson> lessonsById,
        int? ignoreEntryId = null)
    {
        var conflicts = new List<string>();

        // 1. Check teacher availability
        if (!teacher.IsAvailable(timeSlotId))
        {
            conflicts.Add($"Teacher '{teacher.Name}' is unavailable in time slot {timeSlotId}.");
        }

        // 2. Check room capacity and required room type
        if (!room.CanFit(group, lesson.RequiredRoomType))
        {
            if (room.Capacity.HasValue && group.StudentCount.HasValue && room.Capacity.Value < group.StudentCount.Value)
            {
                conflicts.Add($"Room '{room.Number}' (capacity {room.Capacity}) is too small for group '{group.Name}' ({group.StudentCount} students).");
            }
            else
            {
                conflicts.Add($"Room '{room.Number}' (type '{room.RoomType ?? "none"}') does not match required type '{lesson.RequiredRoomType}'.");
            }
        }

        // 3. Check overlaps with existing entries in the same time slot
        foreach (var entry in existingEntries)
        {
            if (ignoreEntryId.HasValue && entry.Id == ignoreEntryId.Value)
                continue;

            if (entry.TimeSlotId != timeSlotId)
                continue;

            // Room conflict
            if (entry.RoomId == room.Id)
            {
                conflicts.Add($"Room '{room.Number}' is already occupied in time slot {timeSlotId}.");
            }

            if (!lessonsById.TryGetValue(entry.LessonId, out var otherLesson))
                continue;

            // Teacher conflict
            if (otherLesson.TeacherId == lesson.TeacherId)
            {
                conflicts.Add($"Teacher '{teacher.Name}' is already teaching '{otherLesson.Subject}' in time slot {timeSlotId}.");
            }

            // Group conflict
            if (otherLesson.GroupId == lesson.GroupId)
            {
                conflicts.Add($"Group '{group.Name}' already has '{otherLesson.Subject}' in time slot {timeSlotId}.");
            }
        }

        return conflicts;
    }

    /// <summary>
    /// Quick boolean helper used by scheduling algorithms during search.
    /// </summary>
    public static bool CanPlace(
        Lesson lesson,
        int timeSlotId,
        Room room,
        Group group,
        Teacher teacher,
        IEnumerable<ScheduleEntry> existingEntries,
        IReadOnlyDictionary<int, Lesson> lessonsById,
        int? ignoreEntryId = null)
    {
        return CheckEntryConflicts(
            lesson,
            timeSlotId,
            room,
            group,
            teacher,
            existingEntries,
            lessonsById,
            ignoreEntryId).Count == 0;
    }
}