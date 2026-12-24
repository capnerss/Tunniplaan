using Microsoft.EntityFrameworkCore;
using Timetable.Application.Interfaces;
using Timetable.Domain.Entities;

namespace Timetable.Infrastructure.Persistence;

public sealed class TimetableRepository : ITimetableRepository
{
    private readonly TimetableDbContext _dbContext;

    public TimetableRepository(TimetableDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Group>> GetGroupsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Groups
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Teacher>> GetTeachersAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Teachers
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Room>> GetRoomsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Rooms
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TimeSlot>> GetTimeSlotsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.TimeSlots
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Lesson>> GetLessonsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Lessons
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ScheduleEntry>> GetScheduleEntriesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.ScheduleEntries
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task SaveScheduleEntriesAsync(
        IEnumerable<ScheduleEntry> entries,
        CancellationToken cancellationToken = default)
    {
        // Replace existing schedule inside a transaction so partial saves never happen
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        await _dbContext.ScheduleEntries.ExecuteDeleteAsync(cancellationToken);

        // Reset IDs to 0 so MS SQL IDENTITY generates fresh primary keys
        var entriesToInsert = entries
            .Select(e => new ScheduleEntry(0, e.LessonId, e.TimeSlotId, e.RoomId))
            .ToList();

        await _dbContext.ScheduleEntries.AddRangeAsync(entriesToInsert, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}