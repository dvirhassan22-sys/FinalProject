using MyFinalProject.Models;

namespace MyFinalProject.Services;

/// <summary>ניהול משתמשים – פעולות למנהל מערכת.</summary>
public class UserService
{
    private readonly DatabaseService _dbs;

    public UserService(DatabaseService dbs) => _dbs = dbs;

    public async Task<List<User>> GetAllAsync()
    {
        var db = await _dbs.GetConnectionAsync();
        return await db.Table<User>().OrderBy(u => u.Username).ToListAsync();
    }

    public async Task<OperationResult> SetRoleAsync(int userId, string role)
    {
        if (role != UserRoles.Admin && role != UserRoles.Registered)
            return OperationResult.Fail("תפקיד לא חוקי");

        var db = await _dbs.GetConnectionAsync();
        var user = await db.FindAsync<User>(userId);
        if (user == null) return OperationResult.Fail("המשתמש לא נמצא");

        user.Role = role;
        await db.UpdateAsync(user);
        return OperationResult.Ok();
    }

    /// <summary>מחיקת משתמש כולל כל המקצועות, המשימות והסשנים שלו.</summary>
    public async Task<OperationResult> DeleteAsync(int userId)
    {
        if (AppSession.CurrentUser?.Id == userId)
            return OperationResult.Fail("לא ניתן למחוק את המשתמש המחובר");

        var db = await _dbs.GetConnectionAsync();
        await db.ExecuteAsync("DELETE FROM StudyTasks WHERE SubjectId IN (SELECT Id FROM Subjects WHERE UserId = ?)", userId);
        await db.ExecuteAsync("DELETE FROM StudySessions WHERE UserId = ?", userId);
        await db.ExecuteAsync("DELETE FROM Subjects WHERE UserId = ?", userId);
        await db.ExecuteAsync("DELETE FROM Users WHERE Id = ?", userId);
        return OperationResult.Ok();
    }
}
