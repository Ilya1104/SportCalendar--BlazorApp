using BlazorCalendar.Domain.Dto;
using SportCalendar.Domain.Entities;

namespace BlazorCalendar.Domain.Mappers
{
    public static class ExercisesMapper
    {
        public static ExercisesDto ToDto(this Exercise entity)
        {
            return new ExercisesDto
            {
                Id = entity.Id,
                ExersiceName = entity.ExersiceName,
                Description = entity.Description,
                ExerciseDate = entity.ExerciseDate,
                ActivityTypes = entity.ActivityTypes!.Select(item => new ActivityTypeDto
                {
                    Id = item.Id,
                    ActivityName = item.ActivityName,
                    UnitName = item.UnitName,
                    UnitType = item.UnitType
                }).ToList()
            };
        }
        public static Exercise ToEntity(this ExercisesDto dto)
        {
            return new Exercise
            {
                ExersiceName = dto.ExersiceName,
                Description = dto.Description,
                ExerciseDate = dto.ExerciseDate,
                ActivityTypes = dto.ActivityTypes.Select(basket => basket.ToEntity()).ToList()
            };
        }

        public static ActivityType ToEntity(this ActivityTypeDto dto)
        {
            return new ActivityType
            {
                ActivityName = dto.ActivityName,
                UnitName = dto.UnitName,
                UnitType = dto.UnitType,
                ExerciseId = dto.Id
            };
        }
    }
}
