namespace MyFinalProject.Models;

/// <summary>
/// מודל תצוגה המאחד נתונים משתי טבלאות (StudyTasks + Subjects) לשימוש ב-CollectionView.
/// </summary>
public class TaskWithSubjectDisplay
{
    public StudyTask Item { get; set; } = new();
    public string SubjectName { get; set; } = string.Empty;      // נשלף מטבלת Subjects
    public string SubjectColorHex { get; set; } = "#512BD4";

    public int TaskId => Item.Id;
    public string TaskTitle => Item.Title;
    public bool IsCompleted => Item.IsCompleted;
    public bool IsOverdue => Item.IsOverdue;
    public bool IsSubTask => Item.ParentTaskId.HasValue;
    public string StatusText => Item.StatusText;
    public string Details => $"{SubjectName} • {Item.TypeText} • {Item.DueDateText}";
    public string ToggleButtonText => IsCompleted ? "↩" : "✓";
}
