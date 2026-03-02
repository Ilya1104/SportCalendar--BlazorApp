namespace BlazorCalendar.Domain.Dto
{
    public class CreateExercisesDto
    {
        public string ExersiceName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime? ExerciseDate { get; set; }
        public ActivityTypeDto? ActivityTypes { get; set; } = null!;
    }
}
