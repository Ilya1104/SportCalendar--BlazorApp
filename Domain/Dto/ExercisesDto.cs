namespace BlazorCalendar.Domain.Dto
{
    public class ExercisesDto:CreateExercisesDto
    {
            public Guid? Id { get; set; }
            public List<ActivityTypeDto> ActivityTypes { get; set; } = null!;

        
    }
}
