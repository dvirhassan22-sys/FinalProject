using MyFinalProject.Services;
using MyFinalProject.Views;

namespace MyFinalProject.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { if (SetProperty(ref _errorMessage, value)) OnPropertyChanged(nameof(HasError)); }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public Command LoginCommand { get; }
    public Command RegisterCommand { get; }
    public Command GuestCommand { get; }

    public LoginViewModel(AuthService auth)
    {
        _auth = auth;
        LoginCommand = new Command(async () => await LoginAsync());
        RegisterCommand = new Command(async () => await GoToAsync(nameof(RegisterPage)));
        GuestCommand = new Command(async () =>
        {
            _auth.ContinueAsGuest();
            await GoToAsync("//MyDayPage");
        });
    }

    private async Task LoginAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            var result = await _auth.LoginAsync(Username, Password);
            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            ErrorMessage = string.Empty;
            Password = string.Empty;
            await GoToAsync("//MyDayPage");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>מנקה את הטופס בכל כניסה למסך (למשל אחרי התנתקות).</summary>
    public void Reset()
    {
        Username = string.Empty;
        Password = string.Empty;
        ErrorMessage = string.Empty;
    }
}
