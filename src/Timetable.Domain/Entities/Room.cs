namespace Timetable.Domain.Entities;

public class Room
{
    public int Id { get; private set; }
    public string Number { get; private set; }
    // Nullable in case room capacity is not specified yet
    public int? Capacity { get; private set; }
    // Optional room type (e.g., "Classroom", "ComputerLab", "Gym")
    public string? RoomType { get; private set; }

    // Parameterless constructor required by EF Core for materialization
    private Room()
    {
        Number = string.Empty;
    }

    public Room(int id, string number, int? capacity = null, string? roomType = null)
    {
        Validate(number, capacity);

        Id = id;
        Number = number.Trim();
        Capacity = capacity;
        RoomType = NormalizeRoomType(roomType);
    }

    public void Update(string number, int? capacity = null, string? roomType = null)
    {
        Validate(number, capacity);

        Number = number.Trim();
        Capacity = capacity;
        RoomType = NormalizeRoomType(roomType);
    }

    // Domain helper
    public bool CanFit(Group group, string? requiredRoomType = null)
    {
        if (Capacity.HasValue && group.StudentCount.HasValue && Capacity.Value < group.StudentCount.Value)
            return false;

        if (!string.IsNullOrWhiteSpace(requiredRoomType))
        {
            if (string.IsNullOrWhiteSpace(RoomType))
                return false;

            if (!string.Equals(RoomType, requiredRoomType.Trim(), StringComparison.OrdinalIgnoreCase))
                return false;
        }

        return true;
    }

    private static string? NormalizeRoomType(string? roomType) =>
        string.IsNullOrWhiteSpace(roomType) ? null : roomType.Trim();

    private static void Validate(string number, int? capacity)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Room number cannot be empty.", nameof(number));

        if (capacity.HasValue && capacity.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Room capacity must be greater than zero.");
    }
}