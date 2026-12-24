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
    public async Task<Group?> GetGroupByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Groups
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<Group> AddGroupAsync(Group group, CancellationToken cancellationToken = default)
    {
        await _dbContext.Groups.AddAsync(group, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return group;
    }

    public async Task<bool> UpdateGroupAsync(Group group, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.Groups.AnyAsync(g => g.Id == group.Id, cancellationToken);
        if (!exists)
            return false;

        _dbContext.Groups.Update(group);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteGroupAsync(int id, CancellationToken cancellationToken = default)
    {
        var deletedRows = await _dbContext.Groups
            .Where(g => g.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return deletedRows > 0;
    }

    public async Task<Teacher?> GetTeacherByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Teachers
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Teacher> AddTeacherAsync(Teacher teacher, CancellationToken cancellationToken = default)
    {
        await _dbContext.Teachers.AddAsync(teacher, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return teacher;
    }

    public async Task<bool> UpdateTeacherAsync(Teacher teacher, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.Teachers.AnyAsync(t => t.Id == teacher.Id, cancellationToken);
        if (!exists)
            return false;

        _dbContext.Teachers.Update(teacher);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteTeacherAsync(int id, CancellationToken cancellationToken = default)
    {
        var deletedRows = await _dbContext.Teachers
            .Where(t => t.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return deletedRows > 0;
    }

    public async Task<Room?> GetRoomByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<Room> AddRoomAsync(Room room, CancellationToken cancellationToken = default)
    {
        await _dbContext.Rooms.AddAsync(room, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return room;
    }

    public async Task<bool> UpdateRoomAsync(Room room, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.Rooms.AnyAsync(r => r.Id == room.Id, cancellationToken);
        if (!exists)
            return false;

        _dbContext.Rooms.Update(room);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteRoomAsync(int id, CancellationToken cancellationToken = default)
    {
        var deletedRows = await _dbContext.Rooms
            .Where(r => r.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return deletedRows > 0;
    }
    public async Task<TimeSlot?> GetTimeSlotByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TimeSlots
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<TimeSlot> AddTimeSlotAsync(TimeSlot timeSlot, CancellationToken cancellationToken = default)
    {
        await _dbContext.TimeSlots.AddAsync(timeSlot, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return timeSlot;
    }

    public async Task<bool> UpdateTimeSlotAsync(TimeSlot timeSlot, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.TimeSlots.AnyAsync(s => s.Id == timeSlot.Id, cancellationToken);
        if (!exists)
            return false;

        _dbContext.TimeSlots.Update(timeSlot);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteTimeSlotAsync(int id, CancellationToken cancellationToken = default)
    {
        var deletedRows = await _dbContext.TimeSlots
            .Where(s => s.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return deletedRows > 0;
    }
    public async Task<Lesson?> GetLessonByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Lessons
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<Lesson> AddLessonAsync(Lesson lesson, CancellationToken cancellationToken = default)
    {
        await _dbContext.Lessons.AddAsync(lesson, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return lesson;
    }

    public async Task<bool> UpdateLessonAsync(Lesson lesson, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.Lessons.AnyAsync(l => l.Id == lesson.Id, cancellationToken);
        if (!exists)
            return false;

        _dbContext.Lessons.Update(lesson);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteLessonAsync(int id, CancellationToken cancellationToken = default)
    {
        var deletedRows = await _dbContext.Lessons
            .Where(l => l.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return deletedRows > 0;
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