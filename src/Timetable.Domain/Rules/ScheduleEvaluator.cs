using Timetable.Domain.Entities;

namespace Timetable.Domain.Rules;

public static class ScheduleEvaluator
{
    /// <summary>
    /// Counts total gaps ("windows") for all student groups across the entire week.
    /// A gap is an empty period between a group's first and last lesson on the same day.
    /// Lower is better (0 = ideal schedule with no gaps).
    /// </summary>
    public static int CountGroupGaps(
        IEnumerable<ScheduleEntry> entries,
        IReadOnlyDictionary<int, Lesson> lessonsById,
        IReadOnlyDictionary<int, TimeSlot> timeSlotsById)
    {
        return CountGapsByKey(entries, lessonsById, timeSlotsById, lesson => lesson.GroupId);
    }

    /// <summary>
    /// Counts total gaps ("windows") for all teachers across the entire week.
    /// </summary>
    public static int CountTeacherGaps(
        IEnumerable<ScheduleEntry> entries,
        IReadOnlyDictionary<int, Lesson> lessonsById,
        IReadOnlyDictionary<int, TimeSlot> timeSlotsById)
    {
        return CountGapsByKey(entries, lessonsById, timeSlotsById, lesson => lesson.TeacherId);
    }

    /// <summary>
    /// Calculates a single penalty score for the schedule (lower is better).
    /// You can adjust weights depending on which constraint matters more.
    /// </summary>
    public static int CalculatePenaltyScore(
        IEnumerable<ScheduleEntry> entries,
        IReadOnlyDictionary<int, Lesson> lessonsById,
        IReadOnlyDictionary<int, TimeSlot> timeSlotsById,
        int groupGapWeight = 10,
        int teacherGapWeight = 5)
    {
        var entryList = entries.ToList();

        int groupGaps = CountGroupGaps(entryList, lessonsById, timeSlotsById);
        int teacherGaps = CountTeacherGaps(entryList, lessonsById, timeSlotsById);

        return (groupGaps * groupGapWeight) + (teacherGaps * teacherGapWeight);
    }

    private static int CountGapsByKey(
        IEnumerable<ScheduleEntry> entries,
        IReadOnlyDictionary<int, Lesson> lessonsById,
        IReadOnlyDictionary<int, TimeSlot> timeSlotsById,
        Func<Lesson, int> entityKeySelector)
    {
        // Collect occupied period numbers grouped by (EntityId, DayOfWeek)
        var periodsByEntityAndDay = new Dictionary<(int EntityId, int DayOfWeek), HashSet<int>>();

        foreach (var entry in entries)
        {
            if (!lessonsById.TryGetValue(entry.LessonId, out var lesson))
                continue;

            if (!timeSlotsById.TryGetValue(entry.TimeSlotId, out var slot))
                continue;

            var key = (entityKeySelector(lesson), slot.DayOfWeek);

            if (!periodsByEntityAndDay.TryGetValue(key, out var periods))
            {
                periods = new HashSet<int>();
                periodsByEntityAndDay[key] = periods;
            }

            periods.Add(slot.PeriodNumber);
        }

        int totalGaps = 0;

        foreach (var periods in periodsByEntityAndDay.Values)
        {
            if (periods.Count <= 1)
                continue;

            int minPeriod = periods.Min();
            int maxPeriod = periods.Max();

            // Span minus occupied count gives the exact number of empty periods in between
            int gaps = (maxPeriod - minPeriod + 1) - periods.Count;
            totalGaps += gaps;
        }

        return totalGaps;
    }
}