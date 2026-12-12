using SQLite;

namespace MyFinalProject.Models;

/// <summary>
/// ישות טבלאית – מקצוע לימוד (מתמטיקה, היסטוריה, כימיה...).
/// כל מקצוע שייך למשתמש אחד ומכיל משימות רבות (StudyTask).
/// </summary>
[Table("Subjects")]
public class Subject
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // מפתח זר למשתמש הבעלים + אינדקס לחיפוש מהיר
    [Indexed, NotNull]
    public int UserId { get; set; }

    [Indexed, NotNull]
    public string Name { get; set; } = string.Empty;

    // צבע לזיהוי המקצוע בגרפים וברשימות (למשל "#512BD4")
    public string ColorHex { get; set; } = "#512BD4";

    // יעד שבועי ללמידה במקצוע (בדקות) – להשוואה בסטטיסטיקות
    public int WeeklyGoalMinutes { get; set; } = 180;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
