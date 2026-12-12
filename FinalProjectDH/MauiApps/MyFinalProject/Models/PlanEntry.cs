namespace MyFinalProject.Models;

/// <summary>
/// שורה אחת בתוכנית של ה-Smart Planner: ביום מסוים, כמה דקות ללמוד איזו משימה.
/// פלט של האלגוריתם – לא נשמר ב-DB.
/// </summary>
public class PlanEntry
{
    public DateTime Date { get; set; }
    public int StudyTaskId { get; set; }
    public string TaskTitle { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Minutes { get; set; }

    // ציון העדיפות שחישב האלגוריתם (להצגת "למה זה שובץ כך")
    public double PriorityScore { get; set; }

    // האם להציג כותרת יום לפני השורה (השורה הראשונה של כל יום)
    public bool ShowDayHeader { get; set; }

    public string DayText => Date.ToString("dddd dd/MM", new System.Globalization.CultureInfo("he-IL"));
    public string MinutesText => Minutes >= 60 ? $"{Minutes / 60}:{Minutes % 60:00} ש'" : $"{Minutes} דק'";
}
