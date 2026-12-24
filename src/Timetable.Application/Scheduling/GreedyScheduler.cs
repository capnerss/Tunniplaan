using Timetable.Application.Interfaces;
using Timetable.Domain.Entities;
using Timetable.Domain.Rules;

namespace Timetable.Application.Scheduling;

public sealed class GreedyScheduler : IScheduleGenerator
{
    public ScheduleGenerationResult Generate(
        IReadOnlyList<Lesson> lessons,
        IReadOnlyList<Group> groups,
        IReadOnlyList<Teacher> teachers,
        IReadOnlyList<Room> rooms,
        IReadOnlyList<TimeSlot> timeSlots)
    {
        var groupsById = groups.ToDictionary(g => g.Id);
        var teachersById = teachers.ToDictionary(t => t.Id);
        var lessonsById = lessons.ToDictionary(l => l.Id);
        var timeSlotsById = timeSlots.ToDictionary(s => s.Id);

        // Sort slots chronologically so the schedule fills naturally from Monday period 1
        var orderedSlots = timeSlots
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.PeriodNumber)
            .ToList();

        // Expand lessons according to LessonsPerWeek.
        // Place constrained lessons first (specific room type, larger groups) to reduce dead ends.
        var sessionsToPlace = lessons
            .SelectMany(lesson => Enumerable.Repeat(lesson, lesson.LessonsPerWeek))
            .OrderByDescending(l => !string.IsNullOrWhiteSpace(l.RequiredRoomType))
            .ThenByDescending(l => groupsById.TryGetValue(l.GroupId, out var g) ? g.StudentCount ?? 0 : 0)
            .ToList();

        var placedEntries = new List<ScheduleEntry>();
        var unplacedLessonIds = new List<int>();
        int nextEntryId = 1;

        foreach (var lesson in sessionsToPlace)
        {
            if (!groupsById.TryGetValue(lesson.GroupId, out var group) ||
                !teachersById.TryGetValue(lesson.TeacherId, out var teacher))
            {
                unplacedLessonIds.Add(lesson.Id);
                continue;
            }

            bool placed = false;

            foreach (var slot in orderedSlots)
            {
                foreach (var room in rooms)
                {
                    bool canPlace = ConflictChecker.CanPlace(
                        lesson,
                        slot.Id,
                        room,
                        group,
                        teacher,
                        placedEntries,
                        lessonsById);

                    if (canPlace)
                    {
                        placedEntries.Add(new ScheduleEntry(nextEntryId++, lesson.Id, slot.Id, room.Id));
                        placed = true;
                        break;
                    }
                }

                if (placed)
                    break;
            }

            if (!placed)
            {
                unplacedLessonIds.Add(lesson.Id);
            }
        }

        int penaltyScore = ScheduleEvaluator.CalculatePenaltyScore(
            placedEntries,
            lessonsById,
            timeSlotsById);

        return new ScheduleGenerationResult(placedEntries, unplacedLessonIds, penaltyScore);
    }
}