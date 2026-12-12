using MyFinalProject.Models;
using MyFinalProject.Services;

namespace MyFinalProject.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _email = string.Empty;
    private string _dailyMinutesText = "120";
    private string _errorMessage = string.Empty;

    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public string ConfirmPassword { get => _confirmPassword; set => SetProperty(ref _confirmPassword, value); }
    public string FirstName { get => _firstName; set => SetProperty(ref _firstName, value); }
    public string LastName { get => _lastName; set => SetProperty(ref _lastName, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public string DailyMinutesText { get => _dailyMinutesText; set => SetProperty(ref _dailyMinutesText, value); }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { if (SetProperty(ref _errorMessage, value)) OnPropertyChanged(nameof(HasError)); }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public Command RegisterCommand { get; }
    public Command BackCommand { get; }

    public RegisterViewModel(AuthService auth)
    {
        _auth = auth;
        RegisterCommand = new Command(async () => await RegisterAsync());
        BackCommand = new Command(async () => await GoToAsync(".."));
    }

    private async Task RegisterAsync()
    {
        if (IsBusy) return;

        if (!int.TryParse(DailyMinutesText, out var dailyMinutes))
        {
            ErrorMessage = "זמן הלמידה היומי חייב להיות מספר";
            return;
        }

        IsBusy = true;
        try
        {
            var user = new User
            {
                Username = Username,
                FirstName = FirstName,
                LastName = LastName?.Trim() ?? string.Empty,
                Email = Email?.Trim() ?? string.Empty,
                DailyStudyMinutes = dailyMinutes
            };

            var result = await _auth.RegisterAsync(user, Password, ConfirmPassword);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            // איפוס הטופס ומעבר למסך הבית (המשתמש כבר מחובר)
            Username = Password = ConfirmPassword = FirstName = LastName = Email = string.Empty;
            ErrorMessage = string.Empty;
            await GoToAsync("//MyDayPage");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
