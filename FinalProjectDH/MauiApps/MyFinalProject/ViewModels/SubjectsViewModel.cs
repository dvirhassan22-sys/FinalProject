using System.Collections.ObjectModel;
using MyFinalProject.Models;
using MyFinalProject.Services;

namespace MyFinalProject.ViewModels;

/// <summary>ניהול מקצועות: הוספה, מחיקה והגדרת יעד שבועי.</summary>
public class SubjectsViewModel : BaseViewModel
{
    private readonly SubjectService _subjects;

    private string _newName = string.Empty;
    private string _weeklyGoalText = "180";
    private ColorOption? _selectedColor;
    private string _errorMessage = string.Empty;

    public ObservableCollection<Subject> Subjects { get; } = new();
    public List<ColorOption> ColorOptions { get; } = ColorOption.GetAll();

    public string NewName { get => _newName; set => SetProperty(ref _newName, value); }
    public string WeeklyGoalText { get => _weeklyGoalText; set => SetProperty(ref _weeklyGoalText, value); }
    public ColorOption? SelectedColor { get => _selectedColor; set => SetProperty(ref _selectedColor, value); }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { if (SetProperty(ref _errorMessage, value)) OnPropertyChanged(nameof(HasError)); }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
    public bool IsEmpty => Subjects.Count == 0;

    public Command AddCommand { get; }
    public Command<Subject> DeleteCommand { get; }

    public SubjectsViewModel(SubjectService subjects)
    {
        _subjects = subjects;
        _selectedColor = ColorOptions[0];
        AddCommand = new Command(async () => await AddAsync());
        DeleteCommand = new Command<Subject>(async s => await DeleteAsync(s));
    }

    public async Task LoadAsync()
    {
        RefreshSessionState();
        Subjects.Clear();
        if (IsGuest)
        {
            OnPropertyChanged(nameof(IsEmpty));
            return;
        }

        foreach (var s in await _subjects.GetSubjectsAsync(CurrentUserId)) Subjects.Add(s);
        OnPropertyChanged(nameof(IsEmpty));
    }

    private async Task AddAsync()
    {
        if (!int.TryParse(WeeklyGoalText, out var goal))
        {
            ErrorMessage = "היעד השבועי חייב להיות מספר דקות";
            return;
        }

        var subject = new Subject
        {
            UserId = CurrentUserId,
            Name = NewName,
            ColorHex = SelectedColor?.Hex ?? "#512BD4",
            WeeklyGoalMinutes = goal
        };

        var result = await _subjects.AddAsync(subject);
        if (!result.IsSuccess)
        {
            ErrorMessage = result.ErrorMessage;
            return;
        }

        NewName = string.Empty;
        ErrorMessage = string.Empty;
        await LoadAsync();
    }

    private async Task DeleteAsync(Subject? subject)
    {
        if (subject == null) return;
        if (!await ConfirmAsync("מחיקת מקצוע", $"למחוק את '{subject.Name}' יחד עם כל המשימות וההיסטוריה שלו?")) return;
        await _subjects.DeleteAsync(subject.Id);
        await LoadAsync();
    }
}
