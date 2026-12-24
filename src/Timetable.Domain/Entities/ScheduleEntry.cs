namespace Timetable.Domain.Entities;

public class ScheduleEntry
{
    public int Id { get; private set; }
    public int LessonId { get; private set; }
    public int TimeSlotId { get; private set; }
    public int RoomId { get; private set; }

    // Parameterless constructor required by EF Core for materialization
    private ScheduleEntry()
    {
    }

    public ScheduleEntry(int id, int lessonId, int timeSlotId, int roomId)
    {
        Validate(lessonId, timeSlotId, roomId);

        Id = id;
        LessonId = lessonId;
        TimeSlotId = timeSlotId;
        RoomId = roomId;
    }

    // Used by local search or manual adjustments to move a lesson to another slot/room
    public void Reschedule(int timeSlotId, int roomId)
    {
        Validate(LessonId, timeSlotId, roomId);

        TimeSlotId = timeSlotId;
        RoomId = roomId;
    }

    private static void Validate(int lessonId, int timeSlotId, int roomId)
    {
        if (lessonId <= 0)
            throw new ArgumentOutOfRangeException(nameof(lessonId), "Lesson ID must be greater than zero.");

        if (timeSlotId <= 0)
            throw new ArgumentOutOfRangeException(nameof(timeSlotId), "TimeSlot ID must be greater than zero.");

        if (roomId <= 0)
            throw new ArgumentOutOfRangeException(nameof(roomId), "Room ID must be greater than zero.");
    }
}