namespace BlazorCalendar.Domain.Dto
{
    public class ActivityTypeDto
    {
        public Guid? Id { get; set; }
        public string ActivityName { get; set; } = null!;
        public string UnitName { get; set; } = null!;
        public string UnitType { get; set; } = null!;
    }
}
