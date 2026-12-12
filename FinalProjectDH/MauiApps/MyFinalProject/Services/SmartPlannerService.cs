using MyFinalProject.Models;

namespace MyFinalProject.Services;

/// <summary>
/// Smart Planner – אלגוריתם שמשבץ משימות פתוחות בלוח הזמנים לפי זמן פנוי ביום.
///
/// עקרון האלגוריתם (Greedy עם ציון עדיפות דינמי):
///  1. לכל משימה מחשבים "יום אחרון לעבודה": מבחן – היום שלפני המבחן; אחרת – יום ההגשה.
///  2. עוברים יום אחר יום החל מהיום. בכל יום יש "תקציב" של DailyMinutes דקות.
///  3. בכל פעם שיש זמן פנוי ביום, בוחרים את המשימה עם ציון העדיפות הגבוה ביותר:
///       Score = Urgency*1.0 + Importance*1.5 + Difficulty*1.0 + Effort*0.5   (מבחן × 1.2)
///       Urgency = 10 / (ימים שנותרו עד היום האחרון, מינימום 1)
///       Effort  = שעות עבודה שנותרו
///     ומחלקים את הציון ב-(1 + דקות שכבר שובצו לאותה משימה היום / 60) – כדי לגוון בין משימות.
///  4. משבצים בלוק של עד 60 דקות, מקטינים את הזמן שנותר למשימה ואת תקציב היום.
///  5. משימה שנשארו לה דקות אחרי היום האחרון שלה – נוספת אזהרה (לא ניתן להספיק).
/// </summary>
public class SmartPlannerService
{
    public const int MaxChunkMinutes = 60;
    public const int MaxHorizonDays = 30;

    private const double UrgencyWeight = 1.0;
    private const double ImportanceWeight = 1.5;
    private const double DifficultyWeight = 1.0;
    private const double EffortWeight = 0.5;
    private const double ExamMultiplier = 1.2;

    private readonly TaskService _tasks;
    private readonly SubjectService _subjects;

    public SmartPlannerService(TaskService tasks, SubjectService subjects)
    {
        _tasks = tasks;
        _subjects = subjects;
    }

    public async Task<PlanResult> GeneratePlanAsync(int userId, int dailyMinutes)
    {
        var tasks = await _tasks.GetAllForUserAsync(userId);
        var subjects = await _subjects.GetSubjectsAsync(userId);
        var names = subjects.ToDictionary(s => s.Id, s => s.Name);
        return BuildPlan(tasks, names, dailyMinutes, DateTime.Today);
    }

    private class WorkItem
    {
        public StudyTask Task { get; set; } = new();
        public int Remaining { get; set; }
        public DateTime LastDay { get; set; }
    }

    /// <summary>פונקציה טהורה (ללא גישה ל-DB) – קל לבדוק ולהסביר.</summary>
    public PlanResult BuildPlan(IEnumerable<StudyTask> tasks, IDictionary<int, string> subjectNames,
                                int dailyMinutes, DateTime startDate)
    {
        var result = new PlanResult { DailyMinutes = dailyMinutes };
        startDate = startDate.Date;
        var all = tasks.ToList();

        // משימת אב שיש לה תתי-משימות פתוחות – העבודה מתבצעת בתתי-המשימות
        var parentsWithChildren = all
            .Where(t => !t.IsCompleted && t.ParentTaskId.HasValue)
            .Select(t => t.ParentTaskId!.Value)
            .ToHashSet();

        var work = all
            .Where(t => !t.IsCompleted && t.RemainingMinutes > 0 && !parentsWithChildren.Contains(t.Id))
            .Select(t => new WorkItem { Task = t, Remaining = t.RemainingMinutes, LastDay = LastWorkDay(t, startDate) })
            .ToList();

        if (work.Count == 0 || dailyMinutes <= 0)
            return result;

        var horizonEnd = work.Max(w => w.LastDay);
        var cap = startDate.AddDays(MaxHorizonDays);
        if (horizonEnd > cap) horizonEnd = cap;

        for (var day = startDate; day <= horizonEnd; day = day.AddDays(1))
        {
            var capacity = dailyMinutes;
            var plannedToday = new Dictionary<int, int>();

            while (capacity > 0)
            {
                var candidates = work.Where(w => w.Remaining > 0 && w.LastDay >= day).ToList();
                if (candidates.Count == 0) break;

                var best = candidates
                    .OrderByDescending(w => Score(w, day, plannedToday.GetValueOrDefault(w.Task.Id)))
                    .First();

                var score = Score(best, day, plannedToday.GetValueOrDefault(best.Task.Id));
                var chunk = Math.Min(Math.Min(capacity, best.Remaining), MaxChunkMinutes);

                var existing = result.Entries.FirstOrDefault(e => e.Date == day && e.StudyTaskId == best.Task.Id);
                if (existing != null)
                {
                    existing.Minutes += chunk;
                }
                else
                {
                    result.Entries.Add(new PlanEntry
                    {
                        Date = day,
                        StudyTaskId = best.Task.Id,
                        TaskTitle = best.Task.Title,
                        SubjectName = subjectNames.TryGetValue(best.Task.SubjectId, out var n) ? n : string.Empty,
                        Minutes = chunk,
                        PriorityScore = Math.Round(score, 2)
                    });
                }

                plannedToday[best.Task.Id] = plannedToday.GetValueOrDefault(best.Task.Id) + chunk;
                best.Remaining -= chunk;
                capacity -= chunk;
            }
        }

        // מיון לפי יום ואז לפי עדיפות, וסימון השורה הראשונה בכל יום (לכותרת יום בתצוגה)
        result.Entries = result.Entries.OrderBy(e => e.Date).ThenByDescending(e => e.PriorityScore).ToList();
        FixHeaders(result.Entries);

        // אזהרות על משימות שלא ניתן להספיק
        foreach (var w in work.Where(w => w.Remaining > 0))
        {
            var subject = subjectNames.TryGetValue(w.Task.SubjectId, out var sn) ? sn : string.Empty;
            result.Warnings.Add(
                $"⚠ '{w.Task.Title}' ({subject}): חסרות {w.Remaining} דקות – לא ניתן להספיק עד {w.LastDay:dd/MM} עם {dailyMinutes} דקות ביום.");
        }

        return result;
    }

    private static void FixHeaders(List<PlanEntry> entries)
    {
        DateTime? last = null;
        foreach (var e in entries)
        {
            e.ShowDayHeader = last != e.Date;
            last = e.Date;
        }
    }

    // היום האחרון שבו ניתן לעבוד על המשימה
    private static DateTime LastWorkDay(StudyTask t, DateTime start)
    {
        var last = t.Type == TaskType.Exam ? t.DueDate.Date.AddDays(-1) : t.DueDate.Date;
        return last < start ? start : last; // משימה שעבר זמנה – לטפל בה כבר היום
    }

    private static double Score(WorkItem w, DateTime day, int plannedTodayMinutes)
    {
        var daysLeft = Math.Max(1, (w.LastDay - day).Days + 1);
        var urgency = 10.0 / daysLeft;
        var effort = w.Remaining / 60.0;

        var score = urgency * UrgencyWeight
                  + w.Task.Importance * ImportanceWeight
                  + w.Task.Difficulty * DifficultyWeight
                  + effort * EffortWeight;

        if (w.Task.Type == TaskType.Exam) score *= ExamMultiplier;

        return score / (1.0 + plannedTodayMinutes / 60.0);
    }
}
