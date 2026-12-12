using System.Collections.ObjectModel;
using Microsoft.Maui.Dispatching;
using MyFinalProject.Models;
using MyFinalProject.Services;

namespace MyFinalProject.ViewModels;

/// <summary>
/// Focus Timer (Pomodoro): למידה + הפסקה. בסיום סבב למידה נשמר StudySession,
/// והזמן מתווסף ל-SpentMinutes של המשימה שנבחרה.
/// </summary>
public class FocusTimerViewModel : BaseViewModel
{
    private readonly SubjectService _subjects;
    private readonly TaskService _tasks;
    private readonly StudySessionService _sessions;

    private readonly FocusTimerState _state = new();
    private IDispatcherTimer? _timer;
    private int _phaseTotalSeconds;

    private Subject? _selectedSubject;
    private StudyTask? _selectedTask;
    private string _focusMinutesText = "25";
    private string _breakMinutesText = "5";
    private string _summaryText = string.Empty;

    public ObservableCollection<Subject> Subjects { get; } = new();
    public ObservableCollection<StudyTask> Tasks { get; } = new();

    public Subject? SelectedSubject
    {
        get => _selectedSubject;
        set { if (SetProperty(ref _selectedSubject, value) && value != null) _ = LoadTasksAsync(); }
    }

    public StudyTask? SelectedTask { get => _selectedTask; set => SetProperty(ref _selectedTask, value); }
    public string FocusMinutesText { get => _focusMinutesText; set => SetProperty(ref _focusMinutesText, value); }
    public string BreakMinutesText { get => _breakMinutesText; set => SetProperty(ref _breakMinutesText, value); }

    public string SummaryText
    {
        get => _summaryText;
        set { if (SetProperty(ref _summaryText, value)) OnPropertyChanged(nameof(HasSummary)); }
    }

    public bool HasSummary => !string.IsNullOrEmpty(SummaryText);

    public string TimeText => _state.TimeText;
    public bool IsRunning => _state.IsRunning;
    public bool IsIdle => !_state.IsRunning;
    public int CompletedRounds => _state.CompletedFocusRounds;

    public string PhaseText => _state.Phase switch
    {
        TimerPhase.Focus => "זמן למידה 🎯",
        TimerPhase.ShortBreak => "הפסקה קצרה ☕",
        TimerPhase.LongBreak => "הפסקה ארוכה 🌴",
        _ => "מוכן להתחלה"
    };

    public Command StartCommand { get; }
    public Command StopCommand { get; }

    public FocusTimerViewModel(SubjectService subjects, TaskService tasks, StudySessionService sessions)
    {
        _subjects = subjects;
        _tasks = tasks;
        _sessions = sessions;

        StartCommand = new Command(async () => await StartAsync());
        StopCommand = new Command(async () => await StopAsync());
        _state.SecondsRemaining = 25 * 60;
    }

    public async Task LoadAsync()
    {
        RefreshSessionState();
        if (IsGuest || _state.IsRunning) return;

        var previousId = SelectedSubject?.Id;
        var list = await _subjects.GetSubjectsAsync(CurrentUserId);
        Subjects.Clear();
        foreach (var s in list) Subjects.Add(s);
        SelectedSubject = Subjects.FirstOrDefault(s => s.Id == previousId) ?? Subjects.FirstOrDefault();
    }

    private async Task LoadTasksAsync()
    {
        if (SelectedSubject == null) return;
        var list = await _tasks.GetPendingBySubjectAsync(SelectedSubject.Id);
        Tasks.Clear();
        Tasks.Add(new StudyTask { Id = 0, Title = "ללא משימה מסוימת" });
        foreach (var t in list) Tasks.Add(t);
        SelectedTask = Tasks[0];
    }

    private async Task StartAsync()
    {
        if (_state.IsRunning) return;

        if (!IsGuest && SelectedSubject == null)
        {
            await AlertAsync("FocusUp", "יש ליצור ולבחור מקצוע לפני תחילת סשן למידה.");
            return;
        }
        if (!int.TryParse(FocusMinutesText, out var focus) || focus < 1 || focus > 180 ||
            !int.TryParse(BreakMinutesText, out var brk) || brk < 1 || brk > 60)
        {
            await AlertAsync("FocusUp", "זמן למידה חייב להיות בין 1 ל-180 דקות, והפסקה בין 1 ל-60 דקות.");
            return;
        }

        _state.FocusMinutes = focus;
        _state.BreakMinutes = brk;
        _state.SubjectId = SelectedSubject?.Id ?? 0;
        _state.StudyTaskId = SelectedTask is { Id: > 0 } ? SelectedTask.Id : null;
        _state.StartedAt = DateTime.Now;
        SummaryText = string.Empty;

        BeginPhase(TimerPhase.Focus, focus * 60);

        _timer ??= Application.Current!.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick -= OnTick;
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private async void OnTick(object? sender, EventArgs e)
    {
        _state.SecondsRemaining--;
        NotifyTimerChanged();

        if (_state.SecondsRemaining > 0) return;

        // עוצרים את הטיימר בזמן השמירה כדי למנוע טיק כפול
        _timer?.Stop();

        if (_state.Phase == TimerPhase.Focus)
        {
            _state.CompletedFocusRounds++;
            await SaveSessionAsync(_state.FocusMinutes);

            var longBreak = _state.CompletedFocusRounds % 4 == 0;
            BeginPhase(longBreak ? TimerPhase.LongBreak : TimerPhase.ShortBreak,
                       (longBreak ? 15 : _state.BreakMinutes) * 60);
            SummaryText = $"✓ הושלם סבב למידה של {_state.FocusMinutes} דקות. זמן להפסקה!";
            _timer?.Start();
        }
        else
        {
            // סיום הפסקה – חוזרים למצב המתנה
            ResetTimer();
            SummaryText += "\nההפסקה הסתיימה. מוכנים לסבב הבא?";
        }
    }

    private async Task StopAsync()
    {
        if (!_state.IsRunning) return;

        var wasFocus = _state.Phase == TimerPhase.Focus;
        var elapsedMinutes = (_phaseTotalSeconds - _state.SecondsRemaining) / 60;

        _timer?.Stop();

        if (wasFocus && elapsedMinutes >= 1)
        {
            await SaveSessionAsync(elapsedMinutes);
            SummaryText = $"הסשן נעצר. נשמרו {elapsedMinutes} דקות למידה.";
        }
        else if (wasFocus)
        {
            SummaryText = "הסשן נעצר לפני דקה – לא נשמר.";
        }

        ResetTimer();
    }

    private void BeginPhase(TimerPhase phase, int seconds)
    {
        _state.Phase = phase;
        _phaseTotalSeconds = seconds;
        _state.SecondsRemaining = seconds;
        NotifyTimerChanged();
    }

    private void ResetTimer()
    {
        _timer?.Stop();
        _state.Phase = TimerPhase.Idle;
        _state.SecondsRemaining = (int.TryParse(FocusMinutesText, out var m) ? m : 25) * 60;
        NotifyTimerChanged();
    }

    private async Task SaveSessionAsync(int minutes)
    {
        // אורח – הטיימר עובד, אבל לא שומרים היסטוריה
        if (minutes < 1 || IsGuest || SelectedSubject == null || SelectedSubject.Id == 0) return;

        await _sessions.AddAsync(new StudySession
        {
            UserId = CurrentUserId,
            SubjectId = SelectedSubject.Id,
            StudyTaskId = _state.StudyTaskId,
            StartedAt = _state.StartedAt ?? DateTime.Now.AddMinutes(-minutes),
            DurationMinutes = minutes
        });
    }

    private void NotifyTimerChanged()
    {
        OnPropertyChanged(nameof(TimeText));
        OnPropertyChanged(nameof(PhaseText));
        OnPropertyChanged(nameof(IsRunning));
        OnPropertyChanged(nameof(IsIdle));
        OnPropertyChanged(nameof(CompletedRounds));
    }
}
