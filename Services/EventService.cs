using SportCalendar.Data;
using Microsoft.EntityFrameworkCore;
using SportCalendar.Domain.Entities;
using System;

namespace SportCalendar.Services
{
    public class ExerciseService(CalendarDbContext db)
    {
        public async Task<List<Exercise>> GetForMonthAsync(int year, int month)
        {
            var from = new DateTime(year, month, 1);
            var to = from.AddMonths(1);

            return await db.Exercises
                           .Include(e => e.ActivityTypes)
                           .Include(e => e.ExerciseStatus)
                           .Where(e => e.IsActive
                                    && e.ExerciseDate.HasValue
                                    && e.ExerciseDate >= from
                                    && e.ExerciseDate < to)
                           .OrderBy(e => e.ExerciseDate)
                           .AsNoTracking()
                           .ToListAsync();
        }

        public async Task<List<Exercise>> GetForDateAsync(DateTime date)
        {
            var d = date.Date;
            return await db.Exercises
                           .Include(e => e.ActivityTypes)
                           .Include(e => e.ExerciseStatus)
                           .Where(e => e.IsActive
                                    && e.ExerciseDate.HasValue
                                    && e.ExerciseDate == d)
                           .OrderBy(e => e.ExersiceName)
                           .AsNoTracking()
                           .ToListAsync();
        }

        public async Task AddAsync(Exercise exercise, List<ActivityType> activities)
        {
            exercise.Id = Guid.NewGuid();
            exercise.CreatedAt = DateTime.UtcNow;
            exercise.IsActive = true;
            exercise.ExerciseDate = exercise.ExerciseDate?.Date;

            foreach (var a in activities)
            {
                a.Id = Guid.NewGuid();
                a.CreatedAt = DateTime.UtcNow;
                a.IsActive = true;
                a.ExerciseId = exercise.Id;
            }

            exercise.ActivityTypes = activities;
            exercise.ExerciseStatus = new ExerciseStatus
            {
                Id = Guid.NewGuid(),
                ExerciseId = exercise.Id,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            db.Exercises.Add(exercise);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Guid id, string name, string description, DateTime? date)
        {
            var ex = await db.Exercises.FindAsync(id)
                     ?? throw new KeyNotFoundException($"Exercise {id} not found.");

            ex.ExersiceName = name;
            ex.Description = description;
            ex.ExerciseDate = date?.Date;

            await db.SaveChangesAsync();
        }

        public async Task ToggleStatusAsync(Guid exerciseId)
        {
            var status = await db.ExerciseStatuses
                                 .FirstOrDefaultAsync(s => s.ExerciseId == exerciseId);

            if (status is null)
            {
                db.ExerciseStatuses.Add(new ExerciseStatus
                {
                    Id = Guid.NewGuid(),
                    ExerciseId = exerciseId,
                    IsCompleted = true,
                    DateChanged = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
            else
            {
                status.IsCompleted = !status.IsCompleted;
                status.DateChanged = DateTime.UtcNow;
            }

            await db.SaveChangesAsync();
        }

        public async Task<List<string>> GetActivityNamesAsync()
            => await db.ActivityTypes
                       .Where(a => a.IsActive)
                       .Select(a => a.ActivityName)
                       .Distinct()
                       .OrderBy(n => n)
                       .AsNoTracking()
                       .ToListAsync();

        public async Task<List<string>> GetUnitNamesAsync()
            => await db.ActivityTypes
                       .Where(a => a.IsActive)
                       .Select(a => a.UnitName)
                       .Distinct()
                       .OrderBy(n => n)
                       .AsNoTracking()
                       .ToListAsync();

        public async Task<List<string>> GetUnitTypesAsync()
            => await db.ActivityTypes
                       .Where(a => a.IsActive)
                       .Select(a => a.UnitType)
                       .Distinct()
                       .OrderBy(n => n)
                       .AsNoTracking()
                       .ToListAsync();

        public async Task AddActivityAsync(Guid exerciseId, ActivityType activity)
        {
            activity.Id = Guid.NewGuid();
            activity.ExerciseId = exerciseId;
            activity.CreatedAt = DateTime.UtcNow;
            activity.IsActive = true;
            db.ActivityTypes.Add(activity);
            await db.SaveChangesAsync();
        }

        public async Task DeleteActivityAsync(Guid activityId)
            => await db.ActivityTypes
                       .Where(a => a.Id == activityId)
                       .ExecuteDeleteAsync();

        public async Task SoftDeleteAsync(Guid id)
            => await db.Exercises
                       .Where(e => e.Id == id)
                       .ExecuteUpdateAsync(s => s.SetProperty(e => e.IsActive, false));
    }
}
