using Timetable.Domain.Entities;
using Timetable.Domain.Rules;
using Xunit;

namespace Timetable.Domain.Tests;

public class ConflictCheckerTests
{
    private static (Group group, Teacher teacher, Room room, Lesson lesson) CreateBaseData(
        int? studentCount = 20,
        int? roomCapacity = 25,
        string? roomType = "Classroom",
        string? requiredRoomType = null,
        IEnumerable<int>? unavailableSlots = null)
    {
        var group = new Group(1, "TARge25", studentCount);
        var teacher = new Teacher(1, "Ivan Ivanov", unavailableSlots);
        var room = new Room(1, "A101", roomCapacity, roomType);
        var lesson = new Lesson(1, "Math", group.Id, teacher.Id, lessonsPerWeek: 1, requiredRoomType);

        return (group, teacher, room, lesson);
    }

    [Fact]
    public void CanPlace_ReturnsTrue_WhenNoConflictsExist()
    {
        var (group, teacher, room, lesson) = CreateBaseData();
        var lessonsById = new Dictionary<int, Lesson> { [lesson.Id] = lesson };

        bool canPlace = ConflictChecker.CanPlace(
            lesson,
            timeSlotId: 1,
            room,
            group,
            teacher,
            existingEntries: Array.Empty<ScheduleEntry>(),
            lessonsById);

        Assert.True(canPlace);
    }

    [Fact]
    public void CheckEntryConflicts_ReturnsError_WhenTeacherIsUnavailable()
    {
        var (group, teacher, room, lesson) = CreateBaseData(unavailableSlots: new[] { 3 });
        var lessonsById = new Dictionary<int, Lesson> { [lesson.Id] = lesson };

        var conflicts = ConflictChecker.CheckEntryConflicts(
            lesson,
            timeSlotId: 3,
            room,
            group,
            teacher,
            Array.Empty<ScheduleEntry>(),
            lessonsById);

        Assert.NotEmpty(conflicts);
        Assert.Contains(conflicts, c => c.Contains("unavailable", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void CheckEntryConflicts_ReturnsError_WhenRoomCapacityIsTooSmall()
    {
        var (group, teacher, room, lesson) = CreateBaseData(studentCount: 30, roomCapacity: 20);
        var lessonsById = new Dictionary<int, Lesson> { [lesson.Id] = lesson };

        var conflicts = ConflictChecker.CheckEntryConflicts(
            lesson,
            timeSlotId: 1,
            room,
            group,
            teacher,
            Array.Empty<ScheduleEntry>(),
            lessonsById);

        Assert.Single(conflicts);
        Assert.Contains("too small", conflicts[0], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CanPlace_ReturnsTrue_WhenStudentCountIsNull()
    {
        // Unknown student count should skip capacity check
        var (group, teacher, room, lesson) = CreateBaseData(studentCount: null, roomCapacity: 10);
        var lessonsById = new Dictionary<int, Lesson> { [lesson.Id] = lesson };

        bool canPlace = ConflictChecker.CanPlace(
            lesson,
            timeSlotId: 1,
            room,
            group,
            teacher,
            Array.Empty<ScheduleEntry>(),
            lessonsById);

        Assert.True(canPlace);
    }

    [Fact]
    public void CheckEntryConflicts_ReturnsError_WhenRoomTypeDoesNotMatch()
    {
        var (group, teacher, room, lesson) = CreateBaseData(
            roomType: "Classroom",
            requiredRoomType: "ComputerLab");
        var lessonsById = new Dictionary<int, Lesson> { [lesson.Id] = lesson };

        var conflicts = ConflictChecker.CheckEntryConflicts(
            lesson,
            timeSlotId: 1,
            room,
            group,
            teacher,
            Array.Empty<ScheduleEntry>(),
            lessonsById);

        Assert.Single(conflicts);
        Assert.Contains("required type", conflicts[0], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CheckEntryConflicts_DetectsRoomTeacherAndGroupOverlaps()
    {
        var (group, teacher, room, lesson1) = CreateBaseData();
        var lesson2 = new Lesson(2, "Physics", group.Id, teacher.Id);

        var lessonsById = new Dictionary<int, Lesson>
        {
            [lesson1.Id] = lesson1,
            [lesson2.Id] = lesson2
        };

        var existing = new[]
        {
            new ScheduleEntry(1, lesson1.Id, timeSlotId: 2, room.Id)
        };

        var conflicts = ConflictChecker.CheckEntryConflicts(
            lesson2,
            timeSlotId: 2,
            room,
            group,
            teacher,
            existing,
            lessonsById);

        // Expecting 3 conflicts: room occupied, teacher busy, group busy
        Assert.Equal(3, conflicts.Count);
    }

    [Fact]
    public void CanPlace_ReturnsTrue_WhenIgnoringSelfEntry()
    {
        var (group, teacher, room, lesson) = CreateBaseData();
        var lessonsById = new Dictionary<int, Lesson> { [lesson.Id] = lesson };

        var existing = new[]
        {
            new ScheduleEntry(10, lesson.Id, timeSlotId: 2, room.Id)
        };

        bool canPlace = ConflictChecker.CanPlace(
            lesson,
            timeSlotId: 2,
            room,
            group,
            teacher,
            existing,
            lessonsById,
            ignoreEntryId: 10);

        Assert.True(canPlace);
    }
}