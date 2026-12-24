namespace Timetable.Domain.Entities;

public class TimeSlot
{
    public int Id { get; private set; }
    // Day index: 1 = Monday, ..., 5 = Friday (or 1..7 if weekends are included)
    public int DayOfWeek { get; private set; }
    // Lesson period number within the day (1, 2, 3, ...)
    public int PeriodNumber { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }

    // Parameterless constructor required by EF Core for materialization
    private TimeSlot()
    {
    }

    public TimeSlot(int id, int dayOfWeek, int periodNumber, TimeOnly startTime, TimeOnly endTime)
    {
        Validate(dayOfWeek, periodNumber, startTime, endTime);

        Id = id;
        DayOfWeek = dayOfWeek;
        PeriodNumber = periodNumber;
        StartTime = startTime;
        EndTime = endTime;
    }

    public void Update(int dayOfWeek, int periodNumber, TimeOnly startTime, TimeOnly endTime)
    {
        Validate(dayOfWeek, periodNumber, startTime, endTime);

        DayOfWeek = dayOfWeek;
        PeriodNumber = periodNumber;
        StartTime = startTime;
        EndTime = endTime;
    }

    private static void Validate(int dayOfWeek, int periodNumber, TimeOnly startTime, TimeOnly endTime)
    {
        if (dayOfWeek is < 1 or > 7)
            throw new ArgumentOutOfRangeException(nameof(dayOfWeek), "Day of week must be between 1 and 7.");

        if (periodNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(periodNumber), "Period number must be greater than zero.");

        if (endTime <= startTime)
            throw new ArgumentException("End time must be after start time.", nameof(endTime));
    }
}
