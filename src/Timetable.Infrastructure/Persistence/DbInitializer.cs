using Microsoft.EntityFrameworkCore;
using Timetable.Domain.Entities;

namespace Timetable.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(TimetableDbContext dbContext)
    {
        // Если данные уже есть — ничего не дублируем
        if (await dbContext.Groups.AnyAsync())
            return;

        // 1. Группы (Id = 0, чтобы MS SQL IDENTITY сгенерировал ключи)
        var groups = new List<Group>
        {
            new(0, "TARge25", 20),
            new(0, "TITpe25", 18),
            new(0, "KRR25", 15)
        };
        await dbContext.Groups.AddRangeAsync(groups);

        // 2. Временные слоты (Пн–Пт, по 4 пары в день)
        var timeSlots = new List<TimeSlot>();
        var periods = new (int Number, TimeOnly Start, TimeOnly End)[]
        {
            (1, new TimeOnly(8, 30), new TimeOnly(10, 0)),
            (2, new TimeOnly(10, 15), new TimeOnly(11, 45)),
            (3, new TimeOnly(12, 15), new TimeOnly(13, 45)),
            (4, new TimeOnly(14, 0), new TimeOnly(15, 30))
        };

        for (int day = 1; day <= 5; day++) // 1 = Mon .. 5 = Fri
        {
            foreach (var p in periods)
            {
                timeSlots.Add(new TimeSlot(0, day, p.Number, p.Start, p.End));
            }
        }
        await dbContext.TimeSlots.AddRangeAsync(timeSlots);

        // 3. Аудитории
        var rooms = new List<Room>
        {
            new(0, "A-201", 25, "ComputerLab"),
            new(0, "A-202", 20, "ComputerLab"),
            new(0, "B-101", 30, "Lecture"),
            new(0, "B-102", 20, "Lecture")
        };
        await dbContext.Rooms.AddRangeAsync(rooms);

        // 4. Преподаватели
        var teachers = new List<Teacher>
        {
            new(0, "Ivan Petrov"),
            new(0, "Anna Kask"),
            new(0, "Mart Tamm"),
            new(0, "Elena Smirnova")
        };
        await dbContext.Teachers.AddRangeAsync(teachers);

        // Сохраняем справочники, чтобы MS SQL присвоил им реальные Id
        await dbContext.SaveChangesAsync();

        // 5. Уроки (Lessons)
        var lessons = new List<Lesson>
        {
            // TARge25
            new(0, "C# Programming", groups[0].Id, teachers[0].Id, lessonsPerWeek: 3, requiredRoomType: "ComputerLab"),
            new(0, "Databases (SQL)", groups[0].Id, teachers[1].Id, lessonsPerWeek: 2, requiredRoomType: "ComputerLab"),
            new(0, "Mathematics", groups[0].Id, teachers[2].Id, lessonsPerWeek: 2, requiredRoomType: "Lecture"),

            // TITpe25
            new(0, "Web Development", groups[1].Id, teachers[0].Id, lessonsPerWeek: 2, requiredRoomType: "ComputerLab"),
            new(0, "Algorithms", groups[1].Id, teachers[1].Id, lessonsPerWeek: 2, requiredRoomType: "ComputerLab"),
            new(0, "English for IT", groups[1].Id, teachers[3].Id, lessonsPerWeek: 2, requiredRoomType: "Lecture"),

            // KRR25
            new(0, "Computer Networks", groups[2].Id, teachers[2].Id, lessonsPerWeek: 2, requiredRoomType: "ComputerLab"),
            new(0, "Project Management", groups[2].Id, teachers[3].Id, lessonsPerWeek: 2, requiredRoomType: "Lecture")
        };

        await dbContext.Lessons.AddRangeAsync(lessons);
        await dbContext.SaveChangesAsync();
    }
}