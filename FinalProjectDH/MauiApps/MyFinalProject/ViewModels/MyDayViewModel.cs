using System.Collections.ObjectModel;
using MyFinalProject.Models;
using MyFinalProject.Services;
using MyFinalProject.Views;

namespace MyFinalProject.ViewModels;

/// <summary>מסך הבית "My Day": סיכום יומי, משימות להיום ולשבוע הקרוב.</summary>
public class MyDayViewModel : BaseViewModel
{
    private readonly TaskService _tasks;
    private readonly StatsService _stats;

    private DaySummary _summary = new();
    private string _greeting = string.Empty;

    public DaySummary Summary { get => _summary; set => SetProperty(ref _summary, value); }
    public string Greeting { get => _greeting; set => SetProperty(ref _greeting, value); }

    public ObservableCollection<TaskWithSubjectDisplay> TodayTasks { get; } = new();
    public ObservableCollection<TaskWithSubjectDisplay> UpcomingTasks { get; } = new();

    public bool HasNoToday => TodayTasks.Count == 0;
    public bool HasNoUpcoming => UpcomingTasks.Count == 0;

    public Command<TaskWithSubjectDisplay> CompleteCommand { get; }
    public Command StartTimerCommand { get; }
    public Command SubjectsCommand { get; }
    public Command AdminCommand { get; }
    public Command LogoutCommand { get; }

    public MyDayViewModel(TaskService tasks, StatsService stats)
    {
        _tasks = tasks;
        _stats = stats;

        CompleteCommand = new Command<TaskWithSubjectDisplay>(async item => await ToggleAsync(item));
        StartTimerCommand = new Command(async () => await GoToAsync("//TimerPage"));
        SubjectsCommand = new Command(async () => await GoToAsync(nameof(SubjectsPage)));
        AdminCommand = new Command(async () => await GoToAsync(nameof(AdminPage)));
        LogoutCommand = new Command(async () =>
        {
            AppSession.Logout();
            await GoToAsync("//LoginPage");
        });
    }

    public async Task LoadAsync()
    {
        RefreshSessionState();
        var name = AppSession.CurrentUser?.FirstName ?? string.Empty;
        Greeting = $"שלום {name} 👋";

        TodayTasks.Clear();
        UpcomingTasks.Clear();

        if (IsGuest)
        {
            Summary = new DaySummary();
            RaiseEmptyFlags();
            return;
        }

        Summary = await _stats.GetDaySummaryAsync(CurrentUserId);

        var criteria = new TaskFilterCriteria { OnlyPending = true, SortBy = TaskSortOption.DueDateSoonest };
        var pending = await _tasks.GetTasksAsync(CurrentUserId, criteria);

        foreach (var t in pending.Where(t => t.Item.DaysLeft <= 0))
            TodayTasks.Add(t);
        foreach (var t in pending.Where(t => t.Item.DaysLeft is >= 1 and <= 7))
            UpcomingTasks.Add(t);

        RaiseEmptyFlags();
    }

    private void RaiseEmptyFlags()
    {
        OnPropertyChanged(nameof(HasNoToday));
        OnPropertyChanged(nameof(HasNoUpcoming));
    }

    private async Task ToggleAsync(TaskWithSubjectDisplay? item)
    {
        if (item == null) return;
        await _tasks.SetCompletedAsync(item.TaskId, !item.IsCompleted);
        await LoadAsync();
    }
}
