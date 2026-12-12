using System.Collections.ObjectModel;
using MyFinalProject.Models;
using MyFinalProject.Services;

namespace MyFinalProject.ViewModels;

/// <summary>מסך ה-Smart Planner: מזינים זמן פנוי ביום ומקבלים תוכנית למידה מוצעת.</summary>
public class PlannerViewModel : BaseViewModel
{
    private readonly SmartPlannerService _planner;

    private string _dailyMinutesText = "120";
    private string _summaryText = string.Empty;
    private string _errorMessage = string.Empty;

    public ObservableCollection<PlanEntry> Plan { get; } = new();
    public ObservableCollection<string> Warnings { get; } = new();

    public string DailyMinutesText { get => _dailyMinutesText; set => SetProperty(ref _dailyMinutesText, value); }
    public string SummaryText { get => _summaryText; set => SetProperty(ref _summaryText, value); }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { if (SetProperty(ref _errorMessage, value)) OnPropertyChanged(nameof(HasError)); }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
    public bool HasPlan => Plan.Count > 0;
    public bool HasWarnings => Warnings.Count > 0;

    public Command GenerateCommand { get; }

    public PlannerViewModel(SmartPlannerService planner)
    {
        _planner = planner;
        GenerateCommand = new Command(async () => await GenerateAsync());
    }

    public Task LoadAsync()
    {
        RefreshSessionState();
        if (!IsGuest && AppSession.CurrentUser != null && Plan.Count == 0)
            DailyMinutesText = AppSession.CurrentUser.DailyStudyMinutes.ToString();
        return Task.CompletedTask;
    }

    private async Task GenerateAsync()
    {
        if (IsGuest) return;

        if (!int.TryParse(DailyMinutesText, out var minutes) || minutes < 15 || minutes > 720)
        {
            ErrorMessage = "יש להזין זמן פנוי ביום בין 15 ל-720 דקות";
            return;
        }
        ErrorMessage = string.Empty;

        IsBusy = true;
        try
        {
            var result = await _planner.GeneratePlanAsync(CurrentUserId, minutes);

            Plan.Clear();
            foreach (var e in result.Entries) Plan.Add(e);
            Warnings.Clear();
            foreach (var w in result.Warnings) Warnings.Add(w);

            SummaryText = result.Entries.Count == 0
                ? "אין משימות פתוחות לשיבוץ 🎉"
                : $"שובצו {result.TotalPlannedMinutes} דקות ב-{result.Entries.Select(e => e.Date).Distinct().Count()} ימים" +
                  (result.IsFeasible ? " – אפשר להספיק הכול ✅" : " – יש משימות שלא ניתן להספיק ⚠");

            OnPropertyChanged(nameof(HasPlan));
            OnPropertyChanged(nameof(HasWarnings));
        }
        finally
        {
            IsBusy = false;
        }
    }
}
