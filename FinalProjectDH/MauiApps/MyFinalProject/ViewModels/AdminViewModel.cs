using System.Collections.ObjectModel;
using MyFinalProject.Models;
using MyFinalProject.Services;

namespace MyFinalProject.ViewModels;

/// <summary>מסך ניהול משתמשים – זמין למנהל בלבד.</summary>
public class AdminViewModel : BaseViewModel
{
    private readonly UserService _users;

    public ObservableCollection<User> Users { get; } = new();

    public Command<User> ToggleRoleCommand { get; }
    public Command<User> DeleteCommand { get; }

    public AdminViewModel(UserService users)
    {
        _users = users;
        ToggleRoleCommand = new Command<User>(async u => await ToggleRoleAsync(u));
        DeleteCommand = new Command<User>(async u => await DeleteAsync(u));
    }

    public async Task LoadAsync()
    {
        RefreshSessionState();
        Users.Clear();
        if (!IsAdmin) return;

        foreach (var u in await _users.GetAllAsync()) Users.Add(u);
    }

    private async Task ToggleRoleAsync(User? user)
    {
        if (user == null || !IsAdmin) return;
        if (user.Id == CurrentUserId)
        {
            await AlertAsync("ניהול משתמשים", "לא ניתן לשנות את התפקיד של המשתמש המחובר.");
            return;
        }

        var newRole = user.IsAdmin ? UserRoles.Registered : UserRoles.Admin;
        var result = await _users.SetRoleAsync(user.Id, newRole);
        if (!result.IsSuccess) await AlertAsync("שגיאה", result.ErrorMessage);
        await LoadAsync();
    }

    private async Task DeleteAsync(User? user)
    {
        if (user == null || !IsAdmin) return;
        if (!await ConfirmAsync("מחיקת משתמש", $"למחוק את '{user.Username}' ואת כל הנתונים שלו?")) return;

        var result = await _users.DeleteAsync(user.Id);
        if (!result.IsSuccess) await AlertAsync("שגיאה", result.ErrorMessage);
        await LoadAsync();
    }
}
