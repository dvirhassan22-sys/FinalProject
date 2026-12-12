namespace MyFinalProject.Models;

/// <summary>
/// DTO לנתונים מחושבים על מקצוע (למסך הסטטיסטיקות ולמסך הבית). לא נשמר ב-DB.
/// </summary>
public class SubjectStats
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#512BD4";

    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int CompletedOnTime { get; set; }
    public int WeeklyGoalMinutes { get; set; }

    // זמן למידה השבוע הנוכחי והשבוע הקודם (בדקות) – להשוואה
    public int ThisWeekMinutes { get; set; }
    public int LastWeekMinutes { get; set; }

    public double CompletionPercentage =>
        TotalTasks > 0 ? Math.Round((double)CompletedTasks / TotalTasks * 100, 1) : 0.0;

    // אחוז המשימות שהושלמו בזמן מתוך אלו שהושלמו
    public double OnTimePercentage =>
        CompletedTasks > 0 ? Math.Round((double)CompletedOnTime / CompletedTasks * 100, 1) : 0.0;

    public double ThisWeekHours => Math.Round(ThisWeekMinutes / 60.0, 1);

    public int WeeklyChangeMinutes => ThisWeekMinutes - LastWeekMinutes;

    // התקדמות מול היעד השבועי (0..1) לפס התקדמות
    public double GoalProgress =>
        WeeklyGoalMinutes > 0 ? Math.Min(1.0, (double)ThisWeekMinutes / WeeklyGoalMinutes) : 0.0;

    public string WeekText => $"{ThisWeekMinutes} / {WeeklyGoalMinutes} דקות השבוע";

    public string ChangeText => WeeklyChangeMinutes switch
    {
        > 0 => $"▲ {WeeklyChangeMinutes} דק' יותר משבוע שעבר",
        < 0 => $"▼ {-WeeklyChangeMinutes} דק' פחות משבוע שעבר",
        _ => "ללא שינוי משבוע שעבר"
    };
}
