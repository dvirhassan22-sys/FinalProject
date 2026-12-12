using SQLite;

namespace MyFinalProject.Models;

/// <summary>
/// ישות טבלאית – סשן למידה שהסתיים ב-Focus Timer (היסטוריית למידה).
/// מזין את מסך הסטטיסטיקות (שעות לפי שבוע ולפי מקצוע).
/// </summary>
[Table("StudySessions")]
public class StudySession
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int UserId { get; set; }

    [Indexed, NotNull]
    public int SubjectId { get; set; }

    // המשימה שעבדו עליה (אופציונלי)
    [Indexed]
    public int? StudyTaskId { get; set; }

    [Indexed]
    public DateTime StartedAt { get; set; } = DateTime.Now;

    // משך הלמידה בפועל בדקות (ללא הפסקות)
    public int DurationMinutes { get; set; }

    [Ignore]
    public string DurationText => DurationMinutes >= 60
        ? $"{DurationMinutes / 60} ש' {DurationMinutes % 60} דק'"
        : $"{DurationMinutes} דק'";
}
