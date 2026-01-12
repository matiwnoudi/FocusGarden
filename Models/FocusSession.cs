namespace FocusGarden.Models;

public class FocusSession
{
    public TimeSpan Duration { get; set; }
    public DateTime Date { get; set; }
    public string Category { get; set; } = string.Empty;

    public FocusSession()
    {
        Date = DateTime.Now;
    }

    public FocusSession(TimeSpan duration, string category)
    {
        Duration = duration;
        Date = DateTime.Now;
        Category = category;
    }
}





