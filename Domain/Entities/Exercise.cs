namespace SportCalendar.Domain.Entities
{
    public class Exercise : BaseEntity
    {
        public string ExersiceName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime? ExerciseDate { get; set; }

        public List<ActivityType>? ActivityTypes { get; set; }
        public ExerciseStatus? ExerciseStatus { get; set; }



     /*   public string ExersiceName { get; set; }
        public string Description { get; set; }
        public DateTime? ExerciseDate { get; set; }

        public ExerciseStatus? ExerciseStatus { get; set; }
        public Guid? ExerciseId { get; set; }
        public List<ActivityType>? ActivityTypes { get; set; }*/

    }
}
