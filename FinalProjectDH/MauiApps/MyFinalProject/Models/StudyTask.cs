using SQLite;

namespace MyFinalProject.Models;

/// <summary>
/// ישות טבלאית – משימה לימודית: שיעורי בית, מבחן או עבודה.
/// שייכת למקצוע (Subject). עבודה גדולה מתחלקת לתתי-משימות באמצעות ParentTaskId.
/// </summary>
[Table("StudyTasks")]
public class StudyTask
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // מפתח זר למקצוע + אינדקס
    [Indexed, NotNull]
    public int SubjectId { get; set; }

    // משימה-אב (null = משימה ראשית). מאפשר חלוקת עבודה גדולה למשימות קטנות
    [Indexed]
    public int? ParentTaskId { get; set; }

    [Indexed, NotNull]
    public string Title { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    [Indexed]
    public TaskType Type { get; set; } = TaskType.Homework;

    // תאריך הגשה / מועד המבחן
    [Indexed]
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(1);

    // רמת קושי וחשיבות: 1 = נמוכה, 2 = בינונית, 3 = גבוהה (קלט ל-Smart Planner)
    public int Difficulty { get; set; } = 2;
    public int Importance { get; set; } = 2;

    // הערכת זמן עבודה כולל (בדקות) וזמן שהושקע בפועל (מתעדכן מה-Focus Timer)
    public int EstimatedMinutes { get; set; } = 60;
    public int SpentMinutes { get; set; }

    [Indexed]
    public bool IsCompleted { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // --- מאפיינים מחושבים לתצוגה בלבד ---
    [Ignore]
    public int RemainingMinutes => Math.Max(0, EstimatedMinutes - SpentMinutes);

    [Ignore]
    public int DaysLeft => (DueDate.Date - DateTime.Today).Days;

    [Ignore]
    public bool IsOverdue => !IsCompleted && DueDate.Date < DateTime.Today;

    [Ignore]
    public bool CompletedOnTime => IsCompleted && CompletedAt.HasValue && CompletedAt.Value.Date <= DueDate.Date;

    [Ignore]
    public string TypeText => Type switch
    {
        TaskType.Exam => "מבחן",
        TaskType.Project => "עבודה",
        _ => "שיעורי בית"
    };

    [Ignore]
    public string DueDateText => DaysLeft switch
    {
        0 => "היום",
        1 => "מחר",
        < 0 => $"באיחור של {-DaysLeft} ימים",
        _ => $"בעוד {DaysLeft} ימים"
    };

    [Ignore]
    public string StatusText => IsCompleted ? "✓ הושלמה" : IsOverdue ? "⚠ באיחור" : "⏳ ממתינה";
}
