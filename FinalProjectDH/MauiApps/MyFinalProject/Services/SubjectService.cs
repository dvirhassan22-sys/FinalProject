using MyFinalProject.Models;

namespace MyFinalProject.Services;

/// <summary>ניהול מקצועות הלימוד של המשתמש.</summary>
public class SubjectService
{
    private readonly DatabaseService _dbs;

    public SubjectService(DatabaseService dbs) => _dbs = dbs;

    public async Task<List<Subject>> GetSubjectsAsync(int userId)
    {
        var db = await _dbs.GetConnectionAsync();
        return await db.Table<Subject>().Where(s => s.UserId == userId).OrderBy(s => s.Name).ToListAsync();
    }

    public async Task<OperationResult> AddAsync(Subject subject)
    {
        subject.Name = (subject.Name ?? string.Empty).Trim();
        if (subject.Name.Length == 0)
            return OperationResult.Fail("יש להזין שם מקצוע");
        if (subject.WeeklyGoalMinutes < 0 || subject.WeeklyGoalMinutes > 3000)
            return OperationResult.Fail("היעד השבועי חייב להיות בין 0 ל-3000 דקות");

        var db = await _dbs.GetConnectionAsync();
        var existing = await GetSubjectsAsync(subject.UserId);
        if (existing.Any(s => s.Name.Equals(subject.Name, StringComparison.OrdinalIgnoreCase)))
            return OperationResult.Fail("כבר קיים מקצוע בשם הזה");

        await db.InsertAsync(subject);
        return OperationResult.Ok();
    }

    /// <summary>מחיקת מקצוע כולל המשימות והסשנים שלו.</summary>
    public async Task DeleteAsync(int subjectId)
    {
        var db = await _dbs.GetConnectionAsync();
        await db.ExecuteAsync("DELETE FROM StudyTasks WHERE SubjectId = ?", subjectId);
        await db.ExecuteAsync("DELETE FROM StudySessions WHERE SubjectId = ?", subjectId);
        await db.ExecuteAsync("DELETE FROM Subjects WHERE Id = ?", subjectId);
    }
}
