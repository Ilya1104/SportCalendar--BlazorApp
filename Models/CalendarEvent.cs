namespace SportCalendar.Models;

public class CalendarEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan? Time { get; set; }
    public string Color { get; set; } = "#c8a96e";

    public string FormattedTime => Time.HasValue
        ? DateTime.Today.Add(Time.Value).ToString("HH:mm")
        : "";
}
