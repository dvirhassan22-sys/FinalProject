using System.Collections.ObjectModel;
using MyFinalProject.Models;
using MyFinalProject.Services;

namespace MyFinalProject.ViewModels;

/// <summary>מסך הסטטיסטיקות: התקדמות לפי מקצוע, השוואת שבועות וגרף 7 ימים.</summary>
public class StatisticsViewModel : BaseViewModel
{
    private readonly StatsService _stats;

    private string _totalsText = string.Empty;
    private string _weekText = string.Empty;
    private string _insightText = string.Empty;

    public ObservableCollection<SubjectStats> SubjectStatsList { get; } = new();
    public ObservableCollection<DailyStudyPoint> Last7Days { get; } = new();

    public string TotalsText { get => _totalsText; set => SetProperty(ref _totalsText, value); }
    public string WeekText { get => _weekText; set => SetProperty(ref _weekText, value); }
    public string InsightText { get => _insightText; set => SetProperty(ref _insightText, value); }

    public bool IsEmpty => SubjectStatsList.Count == 0;

    public StatisticsViewModel(StatsService stats) => _stats = stats;

    public async Task LoadAsync()
    {
        RefreshSessionState();
        SubjectStatsList.Clear();
        Last7Days.Clear();
        if (IsGuest)
        {
            OnPropertyChanged(nameof(IsEmpty));
            return;
        }

        var stats = await _stats.GetSubjectStatsAsync(CurrentUserId);
        var days = await _stats.GetLast7DaysAsync(CurrentUserId);

        foreach (var s in stats) SubjectStatsList.Add(s);
        foreach (var d in days) Last7Days.Add(d);

        var total = stats.Sum(s => s.TotalTasks);
        var completed = stats.Sum(s => s.CompletedTasks);
        var onTime = stats.Sum(s => s.CompletedOnTime);
        var onTimePct = completed > 0 ? Math.Round(100.0 * onTime / completed) : 0;
        TotalsText = $"הושלמו {completed} מתוך {total} משימות • {onTimePct}% מהן הוגשו בזמן";

        var thisWeek = stats.Sum(s => s.ThisWeekMinutes);
        var lastWeek = stats.Sum(s => s.LastWeekMinutes);
        var diff = thisWeek - lastWeek;
        var diffText = diff > 0 ? $"▲ {diff} דק' יותר משבוע שעבר"
                     : diff < 0 ? $"▼ {-diff} דק' פחות משבוע שעבר"
                     : "ללא שינוי משבוע שעבר";
        WeekText = $"השבוע למדת {Math.Round(thisWeek / 60.0, 1)} שעות ({diffText})";

        // תובנה: המקצוע שהכי רחוק מהיעד השבועי שלו
        var neglected = stats.Where(s => s.WeeklyGoalMinutes > 0).OrderBy(s => s.GoalProgress).FirstOrDefault();
        var busiest = stats.OrderByDescending(s => s.ThisWeekMinutes).FirstOrDefault();
        InsightText = neglected != null && busiest != null && busiest.ThisWeekMinutes > 0 && neglected.SubjectId != busiest.SubjectId
            ? $"💡 השקעת הכי הרבה זמן ב{busiest.SubjectName}, ואילו ב{neglected.SubjectName} הגעת רק ל-{Math.Round(neglected.GoalProgress * 100)}% מהיעד השבועי."
            : "💡 התחל סשני למידה בטיימר כדי לקבל תובנות על ההתקדמות שלך.";

        OnPropertyChanged(nameof(IsEmpty));
    }
}
