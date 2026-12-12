namespace MyFinalProject.Models;

/// <summary>
/// סיכום יומי למסך הבית "My Day": משימות להיום, אחוז השלמה וזמן למידה. לא נשמר ב-DB.
/// </summary>
public class DaySummary
{
    public DateTime Date { get; set; } = DateTime.Today;
    public int TasksDueToday { get; set; }
    public int TasksDueTomorrow { get; set; }
    public int CompletedToday { get; set; }
    public int StudyMinutesToday { get; set; }
    public int UpcomingExams { get; set; }

    public double CompletionPercentage =>
        TasksDueToday > 0 ? Math.Round((double)CompletedToday / TasksDueToday * 100, 1) : 0.0;

    public double CompletionFraction => CompletionPercentage / 100.0;

    public string StudyTimeText => StudyMinutesToday >= 60
        ? $"{StudyMinutesToday / 60} ש' {StudyMinutesToday % 60} דק'"
        : $"{StudyMinutesToday} דק'";
}
