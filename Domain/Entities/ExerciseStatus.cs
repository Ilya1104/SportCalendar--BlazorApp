namespace SportCalendar.Domain.Entities
{
    public class ExerciseStatus : BaseEntity
    {
        public DateTime? DateChanged  { get; set; }
        public bool      IsCompleted  { get; set; } = false;

        public Exercise? Exercise   { get; set; }
        public Guid?     ExerciseId { get; set; }
    }
}
