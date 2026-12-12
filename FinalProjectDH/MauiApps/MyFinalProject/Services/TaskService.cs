using MyFinalProject.Models;

namespace MyFinalProject.Services;

/// <summary>ניהול משימות: שליפה עם סינון ומיון, הוספה, סימון כהושלמה ומחיקה.</summary>
public class TaskService
{
    private readonly DatabaseService _dbs;

    public TaskService(DatabaseService dbs) => _dbs = dbs;

    /// <summary>כל המשימות של משתמש (דרך המקצועות שלו).</summary>
    public async Task<List<StudyTask>> GetAllForUserAsync(int userId)
    {
        var db = await _dbs.GetConnectionAsync();
        var subjectIds = (await db.Table<Subject>().Where(s => s.UserId == userId).ToListAsync())
            .Select(s => s.Id).ToHashSet();
        var all = await db.Table<StudyTask>().ToListAsync();
        return all.Where(t => subjectIds.Contains(t.SubjectId)).ToList();
    }

    /// <summary>שליפה עם סינון ומיון לפי TaskFilterCriteria, כולל חיבור לשם המקצוע (Join).</summary>
    public async Task<List<TaskWithSubjectDisplay>> GetTasksAsync(int userId, TaskFilterCriteria f)
    {
        var db = await _dbs.GetConnectionAsync();
        var subjects = await db.Table<Subject>().Where(s => s.UserId == userId).ToListAsync();
        var subjectMap = subjects.ToDictionary(s => s.Id);
        var all = (await db.Table<StudyTask>().ToListAsync()).Where(t => subjectMap.ContainsKey(t.SubjectId));

        IEnumerable<StudyTask> query = all;

        if (f.SelectedSubjectId.HasValue)
            query = query.Where(t => t.SubjectId == f.SelectedSubjectId.Value);
        if (f.SelectedType.HasValue)
            query = query.Where(t => t.Type == f.SelectedType.Value);
        if (f.OnlyPending)
            query = query.Where(t => !t.IsCompleted);
        if (f.OnlyUrgent)
            query = query.Where(t => !t.IsCompleted && t.DaysLeft <= 3);
        if (!string.IsNullOrWhiteSpace(f.SearchText))
        {
            var text = f.SearchText.Trim();
            query = query.Where(t =>
                t.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                t.Notes.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        IEnumerable<StudyTask> sorted = f.SortBy switch
        {
            TaskSortOption.HighestImportance => query.OrderByDescending(t => t.Importance).ThenBy(t => t.DueDate),
            TaskSortOption.HighestDifficulty => query.OrderByDescending(t => t.Difficulty).ThenBy(t => t.DueDate),
            TaskSortOption.Alphabetical => query.OrderBy(t => t.Title),
            _ => query.OrderBy(t => t.IsCompleted).ThenBy(t => t.DueDate)
        };

        return sorted.Select(t => new TaskWithSubjectDisplay
        {
            Item = t,
            SubjectName = subjectMap[t.SubjectId].Name,
            SubjectColorHex = subjectMap[t.SubjectId].ColorHex
        }).ToList();
    }

    /// <summary>משימות פתוחות של מקצוע (לבחירה בטיימר).</summary>
    public async Task<List<StudyTask>> GetPendingBySubjectAsync(int subjectId)
    {
        var db = await _dbs.GetConnectionAsync();
        var list = await db.Table<StudyTask>().Where(t => t.SubjectId == subjectId).ToListAsync();
        return list.Where(t => !t.IsCompleted).OrderBy(t => t.DueDate).ToList();
    }

    /// <summary>משימות ראשיות פתוחות של מקצוע – מועמדות להיות "משימת אב".</summary>
    public async Task<List<StudyTask>> GetParentCandidatesAsync(int subjectId)
    {
        var pending = await GetPendingBySubjectAsync(subjectId);
        return pending.Where(t => !t.ParentTaskId.HasValue).ToList();
    }

    public async Task<OperationResult> AddAsync(StudyTask task)
    {
        task.Title = (task.Title ?? string.Empty).Trim();
        if (task.Title.Length == 0)
            return OperationResult.Fail("יש להזין כותרת למשימה");
        if (task.SubjectId <= 0)
            return OperationResult.Fail("יש לבחור מקצוע");
        if (task.EstimatedMinutes < 5 || task.EstimatedMinutes > 3000)
            return OperationResult.Fail("הערכת הזמן חייבת להיות בין 5 ל-3000 דקות");
        if (task.DueDate.Date < DateTime.Today)
            return OperationResult.Fail("תאריך ההגשה לא יכול להיות בעבר");

        var db = await _dbs.GetConnectionAsync();
        task.CreatedAt = DateTime.Now;
        await db.InsertAsync(task);
        return OperationResult.Ok();
    }

    public async Task SetCompletedAsync(int taskId, bool completed)
    {
        var db = await _dbs.GetConnectionAsync();
        var task = await db.FindAsync<StudyTask>(taskId);
        if (task == null) return;

        task.IsCompleted = completed;
        task.CompletedAt = completed ? DateTime.Now : null;
        await db.UpdateAsync(task);
    }

    /// <summary>מחיקת משימה כולל תתי-המשימות שלה. סשנים קיימים נשמרים (ללא קישור למשימה).</summary>
    public async Task DeleteAsync(int taskId)
    {
        var db = await _dbs.GetConnectionAsync();
        await db.ExecuteAsync("UPDATE StudySessions SET StudyTaskId = NULL WHERE StudyTaskId = ? OR StudyTaskId IN (SELECT Id FROM StudyTasks WHERE ParentTaskId = ?)", taskId, taskId);
        await db.ExecuteAsync("DELETE FROM StudyTasks WHERE ParentTaskId = ?", taskId);
        await db.ExecuteAsync("DELETE FROM StudyTasks WHERE Id = ?", taskId);
    }
}
