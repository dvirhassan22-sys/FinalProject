using System.Collections.ObjectModel;
using MyFinalProject.Models;
using MyFinalProject.Services;
using MyFinalProject.Views;

namespace MyFinalProject.ViewModels;

/// <summary>מסך המשימות: חיפוש, סינון, מיון, סימון כהושלמה ומחיקה.</summary>
public class TasksPageViewModel : BaseViewModel
{
    private readonly TaskService _tasks;
    private readonly SubjectService _subjects;

    private bool _suppressReload;
    private string _searchText = string.Empty;
    private bool _onlyPending = true;
    private Subject? _selectedSubjectFilter;
    private TaskSortOptionItem? _selectedSort;

    public ObservableCollection<TaskWithSubjectDisplay> Items { get; } = new();
    public ObservableCollection<Subject> SubjectFilterOptions { get; } = new();
    public List<TaskSortOptionItem> SortOptions { get; } = TaskSortOptionItem.GetAll();

    public string SearchText
    {
        get => _searchText;
        set { if (SetProperty(ref _searchText, value) && !_suppressReload) _ = LoadTasksAsync(); }
    }

    public bool OnlyPending
    {
        get => _onlyPending;
        set { if (SetProperty(ref _onlyPending, value) && !_suppressReload) _ = LoadTasksAsync(); }
    }

    public Subject? SelectedSubjectFilter
    {
        get => _selectedSubjectFilter;
        set { if (SetProperty(ref _selectedSubjectFilter, value) && !_suppressReload && value != null) _ = LoadTasksAsync(); }
    }

    public TaskSortOptionItem? SelectedSort
    {
        get => _selectedSort;
        set { if (SetProperty(ref _selectedSort, value) && !_suppressReload && value != null) _ = LoadTasksAsync(); }
    }

    public bool IsEmpty => Items.Count == 0;

    public Command AddTaskCommand { get; }
    public Command GoSubjectsCommand { get; }
    public Command<TaskWithSubjectDisplay> ToggleCommand { get; }
    public Command<TaskWithSubjectDisplay> DeleteCommand { get; }

    public TasksPageViewModel(TaskService tasks, SubjectService subjects)
    {
        _tasks = tasks;
        _subjects = subjects;
        _selectedSort = SortOptions[0];

        AddTaskCommand = new Command(async () => await GoToAsync(nameof(AddTaskPage)));
        GoSubjectsCommand = new Command(async () => await GoToAsync(nameof(SubjectsPage)));
        ToggleCommand = new Command<TaskWithSubjectDisplay>(async item => await ToggleAsync(item));
        DeleteCommand = new Command<TaskWithSubjectDisplay>(async item => await DeleteAsync(item));
    }

    public async Task LoadAsync()
    {
        RefreshSessionState();
        if (IsGuest)
        {
            Items.Clear();
            OnPropertyChanged(nameof(IsEmpty));
            return;
        }

        _suppressReload = true;
        try
        {
            var previousId = SelectedSubjectFilter?.Id ?? 0;
            var subjects = await _subjects.GetSubjectsAsync(CurrentUserId);

            SubjectFilterOptions.Clear();
            var all = new Subject { Id = 0, Name = "כל המקצועות" };
            SubjectFilterOptions.Add(all);
            foreach (var s in subjects) SubjectFilterOptions.Add(s);

            SelectedSubjectFilter = SubjectFilterOptions.FirstOrDefault(s => s.Id == previousId) ?? all;
        }
        finally
        {
            _suppressReload = false;
        }

        await LoadTasksAsync();
    }

    private async Task LoadTasksAsync()
    {
        if (IsGuest) return;

        var criteria = new TaskFilterCriteria
        {
            SearchText = SearchText,
            SelectedSubjectId = SelectedSubjectFilter is { Id: > 0 } ? SelectedSubjectFilter.Id : null,
            OnlyPending = OnlyPending,
            SortBy = SelectedSort?.Option ?? TaskSortOption.DueDateSoonest
        };

        var list = await _tasks.GetTasksAsync(CurrentUserId, criteria);

        Items.Clear();
        foreach (var t in list) Items.Add(t);
        OnPropertyChanged(nameof(IsEmpty));
    }

    private async Task ToggleAsync(TaskWithSubjectDisplay? item)
    {
        if (item == null) return;
        await _tasks.SetCompletedAsync(item.TaskId, !item.IsCompleted);
        await LoadTasksAsync();
    }

    private async Task DeleteAsync(TaskWithSubjectDisplay? item)
    {
        if (item == null) return;
        if (!await ConfirmAsync("מחיקת משימה", $"למחוק את '{item.TaskTitle}'? (תתי-משימות יימחקו גם הן)")) return;
        await _tasks.DeleteAsync(item.TaskId);
        await LoadTasksAsync();
    }
}
