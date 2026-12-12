using MyFinalProject.Models;

namespace MyFinalProject.Services;

/// <summary>חישובי סטטיסטיקות: סיכום יומי, נתונים לפי מקצוע וגרף 7 ימים.</summary>
public class StatsService
{
    private readonly TaskService _tasks;
    private readonly SubjectService _subjects;
    private readonly StudySessionService _sessions;

    public StatsService(TaskService tasks, SubjectService subjects, StudySessionService sessions)
    {
        _tasks = tasks;
        _subjects = subjects;
        _sessions = sessions;
    }

    // תחילת השבוע הנוכחי (יום ראשון)
    public static DateTime StartOfWeek(DateTime date) => date.Date.AddDays(-(int)date.DayOfWeek);

    public async Task<DaySummary> GetDaySummaryAsync(int userId)
    {
        var today = DateTime.Today;
        var tasks = await _tasks.GetAllForUserAsync(userId);
        var sessions = await _sessions.GetSessionsAsync(userId, today);

        var dueToday = tasks.Where(t => t.DueDate.Date == today || t.IsOverdue).ToList();

        return new DaySummary
        {
            Date = today,
            TasksDueToday = dueToday.Count,
            CompletedToday = dueToday.Count(t => t.IsCompleted),
            TasksDueTomorrow = tasks.Count(t => t.DueDate.Date == today.AddDays(1) && !t.IsCompleted),
            UpcomingExams = tasks.Count(t => t.Type == TaskType.Exam && !t.IsCompleted &&
                                             t.DaysLeft >= 0 && t.DaysLeft <= 14),
            StudyMinutesToday = sessions.Sum(s => s.DurationMinutes)
        };
    }

    public async Task<List<SubjectStats>> GetSubjectStatsAsync(int userId)
    {
        var subjects = await _subjects.GetSubjectsAsync(userId);
        var tasks = await _tasks.GetAllForUserAsync(userId);
        var thisWeekStart = StartOfWeek(DateTime.Today);
        var lastWeekStart = thisWeekStart.AddDays(-7);
        var sessions = await _sessions.GetSessionsAsync(userId, lastWeekStart);

        return subjects.Select(s =>
        {
            var subjectTasks = tasks.Where(t => t.SubjectId == s.Id).ToList();
            var subjectSessions = sessions.Where(x => x.SubjectId == s.Id).ToList();
            return new SubjectStats
            {
                SubjectId = s.Id,
                SubjectName = s.Name,
                ColorHex = s.ColorHex,
                WeeklyGoalMinutes = s.WeeklyGoalMinutes,
                TotalTasks = subjectTasks.Count,
                CompletedTasks = subjectTasks.Count(t => t.IsCompleted),
                CompletedOnTime = subjectTasks.Count(t => t.CompletedOnTime),
                ThisWeekMinutes = subjectSessions.Where(x => x.StartedAt >= thisWeekStart).Sum(x => x.DurationMinutes),
                LastWeekMinutes = subjectSessions.Where(x => x.StartedAt >= lastWeekStart && x.StartedAt < thisWeekStart)
                                                 .Sum(x => x.DurationMinutes)
            };
        }).ToList();
    }

    public async Task<List<DailyStudyPoint>> GetLast7DaysAsync(int userId)
    {
        var from = DateTime.Today.AddDays(-6);
        var sessions = await _sessions.GetSessionsAsync(userId, from);

        var points = Enumerable.Range(0, 7).Select(i =>
        {
            var date = from.AddDays(i);
            return new DailyStudyPoint
            {
                Date = date,
                Minutes = sessions.Where(s => s.StartedAt.Date == date).Sum(s => s.DurationMinutes)
            };
        }).ToList();

        var max = Math.Max(1, points.Max(p => p.Minutes));
        foreach (var p in points)
            p.BarHeight = Math.Max(4, 100.0 * p.Minutes / max);

        return points;
    }
}
