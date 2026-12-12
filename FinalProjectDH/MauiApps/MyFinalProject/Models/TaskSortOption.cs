namespace MyFinalProject.Models;

/// <summary>אפשרויות מיון לרשימת המשימות.</summary>
public enum TaskSortOption
{
    DueDateSoonest,
    HighestImportance,
    HighestDifficulty,
    Alphabetical
}

/// <summary>מחברת בין ערך ה-enum לטקסט בעברית שמוצג ב-Picker.</summary>
public class TaskSortOptionItem
{
    public TaskSortOption Option { get; set; }
    public string DisplayName { get; set; } = string.Empty;

    public static List<TaskSortOptionItem> GetAll() => new()
    {
        new() { Option = TaskSortOption.DueDateSoonest,     DisplayName = "תאריך הגשה קרוב" },
        new() { Option = TaskSortOption.HighestImportance,  DisplayName = "חשיבות גבוהה" },
        new() { Option = TaskSortOption.HighestDifficulty,  DisplayName = "קושי גבוה" },
        new() { Option = TaskSortOption.Alphabetical,       DisplayName = "לפי א-ב" }
    };
}
