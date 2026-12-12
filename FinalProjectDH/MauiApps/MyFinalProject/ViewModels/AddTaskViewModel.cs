using System.Collections.ObjectModel;
using MyFinalProject.Models;
using MyFinalProject.Services;
using MyFinalProject.Views;

namespace MyFinalProject.ViewModels;

/// <summary>הוספת משימה חדשה (שיעורי בית / מבחן / עבודה), כולל משימת אב אופציונלית.</summary>
public class AddTaskViewModel : BaseViewModel
{
    private readonly TaskService _tasks;
    private readonly SubjectService _subjects;

    private string _title = string.Empty;
    private string _notes = string.Empty;
    private Subject? _selectedSubject;
    private StudyTask? _selectedParent;
    private int _typeIndex;
    private int _difficultyIndex = 1;
    private int _importanceIndex = 1;
    private DateTime _dueDate = DateTime.Today.AddDays(1);
    private string _estimatedMinutesText = "60";
    private string _errorMessage = string.Empty;

    public ObservableCollection<Subject> Subjects { get; } = new();
    public ObservableCollection<StudyTask> ParentOptions { get; } = new();

    public List<string> TypeOptions { get; } = new() { "שיעורי בית", "מבחן", "עבודה" };
    public List<string> LevelOptions { get; } = new() { "נמוכה", "בינונית", "גבוהה" };

    public string Title { get => _title; set => SetProperty(ref _title, value); }
    public string Notes { get => _notes; set => SetProperty(ref _notes, value); }
    public int TypeIndex { get => _typeIndex; set => SetProperty(ref _typeIndex, value); }
    public int DifficultyIndex { get => _difficultyIndex; set => SetProperty(ref _difficultyIndex, value); }
    public int ImportanceIndex { get => _importanceIndex; set => SetProperty(ref _importanceIndex, value); }
    public DateTime DueDate { get => _dueDate; set => SetProperty(ref _dueDate, value); }
    public string EstimatedMinutesText { get => _estimatedMinutesText; set => SetProperty(ref _estimatedMinutesText, value); }
    public DateTime MinimumDate => DateTime.Today;

    public Subject? SelectedSubject
    {
        get => _selectedSubject;
        set { if (SetProperty(ref _selectedSubject, value) && value != null) _ = LoadParentsAsync(); }
    }

    public StudyTask? SelectedParent { get => _selectedParent; set => SetProperty(ref _selectedParent, value); }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { if (SetProperty(ref _errorMessage, value)) OnPropertyChanged(nameof(HasError)); }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
    public bool HasSubjects => Subjects.Count > 0;
    public bool HasNoSubjects => Subjects.Count == 0;

    public Command SaveCommand { get; }
    public Command GoSubjectsCommand { get; }

    public AddTaskViewModel(TaskService tasks, SubjectService subjects)
    {
        _tasks = tasks;
        _subjects = subjects;
        SaveCommand = new Command(async () => await SaveAsync());
        GoSubjectsCommand = new Command(async () => await GoToAsync(nameof(SubjectsPage)));
    }

    public async Task LoadAsync()
    {
        RefreshSessionState();
        if (IsGuest) return;

        var list = await _subjects.GetSubjectsAsync(CurrentUserId);
        var previousId = SelectedSubject?.Id;

        Subjects.Clear();
        foreach (var s in list) Subjects.Add(s);
        OnPropertyChanged(nameof(HasSubjects));
        OnPropertyChanged(nameof(HasNoSubjects));

        SelectedSubject = Subjects.FirstOrDefault(s => s.Id == previousId) ?? Subjects.FirstOrDefault();
        if (SelectedSubject == null) ParentOptions.Clear();
    }

    private async Task LoadParentsAsync()
    {
        if (SelectedSubject == null) return;

        var parents = await _tasks.GetParentCandidatesAsync(SelectedSubject.Id);
        ParentOptions.Clear();
        ParentOptions.Add(new StudyTask { Id = 0, Title = "ללא (משימה ראשית)" });
        foreach (var p in parents) ParentOptions.Add(p);
        SelectedParent = ParentOptions[0];
    }

    private async Task SaveAsync()
    {
        if (IsBusy) return;

        if (!int.TryParse(EstimatedMinutesText, out var minutes))
        {
            ErrorMessage = "הערכת הזמן חייבת להיות מספר דקות";
            return;
        }
        if (SelectedSubject == null)
        {
            ErrorMessage = "יש לבחור מקצוע";
            return;
        }

        IsBusy = true;
        try
        {
            var task = new StudyTask
            {
                SubjectId = SelectedSubject.Id,
                ParentTaskId = SelectedParent is { Id: > 0 } ? SelectedParent.Id : null,
                Title = Title,
                Notes = Notes?.Trim() ?? string.Empty,
                Type = (TaskType)TypeIndex,
                DueDate = DueDate.Date,
                Difficulty = DifficultyIndex + 1,
                Importance = ImportanceIndex + 1,
                EstimatedMinutes = minutes
            };

            var result = await _tasks.AddAsync(task);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            ResetForm();
            await GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ResetForm()
    {
        Title = string.Empty;
        Notes = string.Empty;
        TypeIndex = 0;
        DifficultyIndex = 1;
        ImportanceIndex = 1;
        DueDate = DateTime.Today.AddDays(1);
        EstimatedMinutesText = "60";
        ErrorMessage = string.Empty;
    }
}
