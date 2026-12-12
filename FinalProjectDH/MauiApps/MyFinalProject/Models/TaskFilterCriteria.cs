namespace MyFinalProject.Models;

/// <summary>
/// אורז את כל קריטריוני החיפוש והסינון של מסך המשימות במודל אחד.
/// </summary>
public class TaskFilterCriteria
{
    public string SearchText { get; set; } = string.Empty;
    public int? SelectedSubjectId { get; set; }
    public TaskType? SelectedType { get; set; }
    public bool OnlyPending { get; set; } = true;
    public bool OnlyUrgent { get; set; } = false; // תאריך הגשה בתוך 3 ימים
    public TaskSortOption SortBy { get; set; } = TaskSortOption.DueDateSoonest;
}
