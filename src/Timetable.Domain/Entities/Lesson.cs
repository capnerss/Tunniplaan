namespace Timetable.Domain.Entities;

public class Lesson
{
    public int Id { get; private set; }
    public string Subject { get; private set; }
    public int GroupId { get; private set; }
    public int TeacherId { get; private set; }
    // Optional required room type (e.g., "ComputerLab"); null means any room is allowed
    public string? RequiredRoomType { get; private set; }
    // How many times per week this lesson must be scheduled
    public int LessonsPerWeek { get; private set; }

    // Parameterless constructor required by EF Core for materialization
    private Lesson()
    {
        Subject = string.Empty;
    }

    public Lesson(
        int id,
        string subject,
        int groupId,
        int teacherId,
        int lessonsPerWeek = 1,
        string? requiredRoomType = null)
    {
        Validate(subject, groupId, teacherId, lessonsPerWeek);

        Id = id;
        Subject = subject.Trim();
        GroupId = groupId;
        TeacherId = teacherId;
        LessonsPerWeek = lessonsPerWeek;
        RequiredRoomType = NormalizeRoomType(requiredRoomType);
    }

    public void Update(
        string subject,
        int groupId,
        int teacherId,
        int lessonsPerWeek,
        string? requiredRoomType = null)
    {
        Validate(subject, groupId, teacherId, lessonsPerWeek);

        Subject = subject.Trim();
        GroupId = groupId;
        TeacherId = teacherId;
        LessonsPerWeek = lessonsPerWeek;
        RequiredRoomType = NormalizeRoomType(requiredRoomType);
    }

    private static string? NormalizeRoomType(string? roomType) =>
        string.IsNullOrWhiteSpace(roomType) ? null : roomType.Trim();

    private static void Validate(string subject, int groupId, int teacherId, int lessonsPerWeek)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Subject name cannot be empty.", nameof(subject));

        if (groupId <= 0)
            throw new ArgumentOutOfRangeException(nameof(groupId), "Group ID must be greater than zero.");

        if (teacherId <= 0)
            throw new ArgumentOutOfRangeException(nameof(teacherId), "Teacher ID must be greater than zero.");

        if (lessonsPerWeek <= 0)
            throw new ArgumentOutOfRangeException(nameof(lessonsPerWeek), "Lessons per week must be greater than zero.");
    }
}