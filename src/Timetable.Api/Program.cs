using Microsoft.EntityFrameworkCore;
using Timetable.Application.Interfaces;
using Timetable.Application.Scheduling;
using Timetable.Application.Services;
using Timetable.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core + MS SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<TimetableDbContext>(options =>
    options.UseSqlServer(connectionString));

// Application & Infrastructure DI registrations
builder.Services.AddScoped<ITimetableRepository, TimetableRepository>();
builder.Services.AddScoped<IScheduleGenerator, GreedyScheduler>();
builder.Services.AddScoped<TimetableService>();

var app = builder.Build();

// Seed initial data in Development if DB is empty
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<TimetableDbContext>();
    await DbInitializer.SeedAsync(dbContext);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();