namespace SportCalendar.Domain.Entities
{
    public class ActivityType : BaseEntity
    {
        public string ActivityName { get; set; } = null!;
        public string UnitName     { get; set; } = null!;
        public string UnitType     { get; set; } = null!;

        public Exercise? Exercise   { get; set; }
        public Guid?     ExerciseId { get; set; }
    }
}
