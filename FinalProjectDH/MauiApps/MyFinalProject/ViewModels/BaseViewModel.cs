using System.ComponentModel;
using System.Runtime.CompilerServices;
using MyFinalProject.Models;

namespace MyFinalProject.ViewModels;

/// <summary>מחלקת בסיס לכל ה-ViewModels: INotifyPropertyChanged + מצב משתמש + פעולות משותפות.</summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    // --- מצב המשתמש המחובר (מתוך AppSession) ---
    public bool IsGuest => AppSession.IsGuest;
    public bool IsNotGuest => !AppSession.IsGuest;
    public bool IsAdmin => AppSession.IsAdmin;
    public bool IsNotAdmin => !AppSession.IsAdmin;
    protected int CurrentUserId => AppSession.CurrentUser?.Id ?? 0;

    protected void RefreshSessionState()
    {
        OnPropertyChanged(nameof(IsGuest));
        OnPropertyChanged(nameof(IsNotGuest));
        OnPropertyChanged(nameof(IsAdmin));
        OnPropertyChanged(nameof(IsNotAdmin));
    }

    // כפתור "התחברות / הרשמה" שמופיע בבאנר של מצב אורח
    public Command GoToLoginCommand => new(async () =>
    {
        AppSession.Logout();
        await GoToAsync("//LoginPage");
    });

    protected static Task AlertAsync(string title, string message)
        => Shell.Current.DisplayAlertAsync(title, message, "אישור");

    protected static Task<bool> ConfirmAsync(string title, string message)
        => Shell.Current.DisplayAlertAsync(title, message, "כן", "לא");

    protected static Task GoToAsync(string route) => Shell.Current.GoToAsync(route);
}
