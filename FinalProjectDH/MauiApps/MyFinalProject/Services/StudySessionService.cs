using MyFinalProject.Models;

namespace MyFinalProject.Services;

/// <summary>שמירת סשני למידה מה-Focus Timer ועדכון הזמן שהושקע במשימה.</summary>
public class StudySessionService
{
    private readonly DatabaseService _dbs;

    public StudySessionService(DatabaseService dbs) => _dbs = dbs;

    public async Task AddAsync(StudySession session)
    {
        var db = await _dbs.GetConnectionAsync();
        await db.InsertAsync(session);

        if (session.StudyTaskId.HasValue)
        {
            var task = await db.FindAsync<StudyTask>(session.StudyTaskId.Value);
            if (task != null)
            {
                task.SpentMinutes += session.DurationMinutes;
                await db.UpdateAsync(task);
            }
        }
    }

    public async Task<List<StudySession>> GetSessionsAsync(int userId, DateTime? from = null)
    {
        var db = await _dbs.GetConnectionAsync();
        var list = await db.Table<StudySession>().Where(s => s.UserId == userId).ToListAsync();
        return from.HasValue ? list.Where(s => s.StartedAt >= from.Value).ToList() : list;
    }
}
