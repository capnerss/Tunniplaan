using Timetable.Domain.Entities;
using Timetable.Domain.Rules;
using Xunit;

namespace Timetable.Domain.Tests;

public class ScheduleEvaluatorTests
{
    private static Dictionary<int, TimeSlot> CreateMondaySlots() => new()
    {
        [1] = new TimeSlot(1, dayOfWeek: 1, periodNumber: 1, new TimeOnly(8, 30), new TimeOnly(10, 0)),
        [2] = new TimeSlot(2, dayOfWeek: 1, periodNumber: 2, new TimeOnly(10, 15), new TimeOnly(11, 45)),
        [3] = new TimeSlot(3, dayOfWeek: 1, periodNumber: 3, new TimeOnly(12, 15), new TimeOnly(13, 45)),
        [4] = new TimeSlot(4, dayOfWeek: 1, periodNumber: 4, new TimeOnly(14, 0), new TimeOnly(15, 30))
    };

    [Fact]
    public void CountGroupGaps_ReturnsZero_WhenLessonsAreConsecutive()
    {
        var slots = CreateMondaySlots();
        var lessons = new Dictionary<int, Lesson>
        {
            [1] = new Lesson(1, "Math", groupId: 1, teacherId: 1),
            [2] = new Lesson(2, "English", groupId: 1, teacherId: 2)
        };

        var entries = new[]
        {
            new ScheduleEntry(1, lessonId: 1, timeSlotId: 1, roomId: 1),
            new ScheduleEntry(2, lessonId: 2, timeSlotId: 2, roomId: 1)
        };

        int gaps = ScheduleEvaluator.CountGroupGaps(entries, lessons, slots);

        Assert.Equal(0, gaps);
    }

    [Fact]
    public void CountGroupGaps_ReturnsExactGapCount_WhenWindowExists()
    {
        var slots = CreateMondaySlots();
        var lessons = new Dictionary<int, Lesson>
        {
            [1] = new Lesson(1, "Math", groupId: 1, teacherId: 1),
            [2] = new Lesson(2, "Programming", groupId: 1, teacherId: 2)
        };

        // Periods 1 and 4 occupied -> periods 2 and 3 are empty (2 gaps)
        var entries = new[]
        {
            new ScheduleEntry(1, lessonId: 1, timeSlotId: 1, roomId: 1),
            new ScheduleEntry(2, lessonId: 2, timeSlotId: 4, roomId: 1)
        };

        int gaps = ScheduleEvaluator.CountGroupGaps(entries, lessons, slots);

        Assert.Equal(2, gaps);
    }

    [Fact]
    public void CalculatePenaltyScore_CombinesGroupAndTeacherWeights()
    {
        var slots = CreateMondaySlots();
        var lessons = new Dictionary<int, Lesson>
        {
            [1] = new Lesson(1, "Math", groupId: 1, teacherId: 1),
            [2] = new Lesson(2, "Physics", groupId: 1, teacherId: 1)
        };

        // Both group 1 and teacher 1 have periods 1 and 3 -> 1 gap each
        var entries = new[]
        {
            new ScheduleEntry(1, lessonId: 1, timeSlotId: 1, roomId: 1),
            new ScheduleEntry(2, lessonId: 2, timeSlotId: 3, roomId: 1)
        };

        int score = ScheduleEvaluator.CalculatePenaltyScore(
            entries,
            lessons,
            slots,
            groupGapWeight: 10,
            teacherGapWeight: 5);

        Assert.Equal(15, score);
    }
}