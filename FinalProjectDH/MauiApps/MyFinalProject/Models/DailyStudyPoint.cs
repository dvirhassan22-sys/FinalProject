namespace MyFinalProject.Models;

/// <summary>נקודה בגרף "זמן למידה ב-7 הימים האחרונים". לא נשמר ב-DB.</summary>
public class DailyStudyPoint
{
    public DateTime Date { get; set; }
    public int Minutes { get; set; }

    // גובה העמודה בגרף (בפיקסלים), מחושב ביחס לערך המקסימלי
    public double BarHeight { get; set; } = 4;

    public string Label => Date.ToString("dd/MM");
    public string MinutesText => $"{Minutes}'";
}
