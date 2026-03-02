using SportCalendar.Data;
using Microsoft.EntityFrameworkCore;
using SportCalendar.Domain.Entities;
using System;

namespace SportCalendar.Services
{
    /// <summary>
    /// CRUD-сервис для тренировок (Exercise + ActivityType + ExerciseStatus).
    /// Scoped — один экземпляр на Blazor-сессию.
    /// </summary>
    public class ExerciseService(CalendarDbContext db)
    {
        // ── Read ──────────────────────────────────────────────────

        /// <summary>Все тренировки за месяц с активностями и статусом.</summary>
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

        /// <summary>Все тренировки за конкретный день.</summary>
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

        // ── Create ────────────────────────────────────────────────

        /// <summary>
        /// Добавить тренировку с начальным списком активностей.
        /// Автоматически создаёт ExerciseStatus (IsCompleted = false).
        /// </summary>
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

        // ── Update ────────────────────────────────────────────────

        /// <summary>Обновить основные данные тренировки.</summary>
        public async Task UpdateAsync(Guid id, string name, string description, DateTime? date)
        {
            var ex = await db.Exercises.FindAsync(id)
                     ?? throw new KeyNotFoundException($"Exercise {id} not found.");

            ex.ExersiceName = name;
            ex.Description = description;
            ex.ExerciseDate = date?.Date;

            await db.SaveChangesAsync();
        }

        /// <summary>Переключить статус выполнения тренировки.</summary>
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

        /// <summary>Уникальные значения ActivityName из таблицы ActivityTypes.</summary>
        public async Task<List<string>> GetActivityNamesAsync()
            => await db.ActivityTypes
                       .Where(a => a.IsActive)
                       .Select(a => a.ActivityName)
                       .Distinct()
                       .OrderBy(n => n)
                       .AsNoTracking()
                       .ToListAsync();

        /// <summary>Уникальные значения UnitName из таблицы ActivityTypes.</summary>
        public async Task<List<string>> GetUnitNamesAsync()
            => await db.ActivityTypes
                       .Where(a => a.IsActive)
                       .Select(a => a.UnitName)
                       .Distinct()
                       .OrderBy(n => n)
                       .AsNoTracking()
                       .ToListAsync();

        /// <summary>Уникальные значения UnitType из таблицы ActivityTypes.</summary>
        public async Task<List<string>> GetUnitTypesAsync()
            => await db.ActivityTypes
                       .Where(a => a.IsActive)
                       .Select(a => a.UnitType)
                       .Distinct()
                       .OrderBy(n => n)
                       .AsNoTracking()
                       .ToListAsync();

        /// <summary>Добавить активность к существующей тренировке.</summary>
        public async Task AddActivityAsync(Guid exerciseId, ActivityType activity)
        {
            activity.Id = Guid.NewGuid();
            activity.ExerciseId = exerciseId;
            activity.CreatedAt = DateTime.UtcNow;
            activity.IsActive = true;
            db.ActivityTypes.Add(activity);
            await db.SaveChangesAsync();
        }

        /// <summary>Удалить активность.</summary>
        public async Task DeleteActivityAsync(Guid activityId)
            => await db.ActivityTypes
                       .Where(a => a.Id == activityId)
                       .ExecuteDeleteAsync();

        // ── Delete ────────────────────────────────────────────────

        /// <summary>Мягкое удаление тренировки (IsActive = false).</summary>
        public async Task SoftDeleteAsync(Guid id)
            => await db.Exercises
                       .Where(e => e.Id == id)
                       .ExecuteUpdateAsync(s => s.SetProperty(e => e.IsActive, false));
    }
}
