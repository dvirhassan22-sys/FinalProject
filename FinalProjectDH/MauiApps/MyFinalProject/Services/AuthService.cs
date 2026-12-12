using MyFinalProject.Models;

namespace MyFinalProject.Services;

/// <summary>התחברות, הרשמה ומצב אורח.</summary>
public class AuthService
{
    private readonly DatabaseService _dbs;

    public AuthService(DatabaseService dbs) => _dbs = dbs;

    public async Task<AuthResult> LoginAsync(string username, string password)
    {
        username = (username ?? string.Empty).Trim();
        if (username.Length == 0 || string.IsNullOrEmpty(password))
            return new AuthResult { ErrorMessage = "יש להזין שם משתמש וסיסמה" };

        var db = await _dbs.GetConnectionAsync();
        var user = await db.Table<User>().Where(u => u.Username == username).FirstOrDefaultAsync();

        if (user == null || !PasswordHasher.Verify(password, user.Password))
            return new AuthResult { ErrorMessage = "שם משתמש או סיסמה שגויים" };

        AppSession.CurrentUser = user;
        return new AuthResult { IsSuccess = true, AuthenticatedUser = user };
    }

    public async Task<AuthResult> RegisterAsync(User user, string password, string confirmPassword)
    {
        user.Username = (user.Username ?? string.Empty).Trim();
        user.FirstName = (user.FirstName ?? string.Empty).Trim();

        if (user.Username.Length < 3)
            return new AuthResult { ErrorMessage = "שם המשתמש חייב להכיל לפחות 3 תווים" };
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            return new AuthResult { ErrorMessage = "הסיסמה חייבת להכיל לפחות 6 תווים" };
        if (password != confirmPassword)
            return new AuthResult { ErrorMessage = "הסיסמאות אינן תואמות" };
        if (user.FirstName.Length == 0)
            return new AuthResult { ErrorMessage = "יש להזין שם פרטי" };
        if (!string.IsNullOrWhiteSpace(user.Email) && !user.Email.Contains('@'))
            return new AuthResult { ErrorMessage = "כתובת האימייל אינה תקינה" };
        if (user.DailyStudyMinutes < 15 || user.DailyStudyMinutes > 720)
            return new AuthResult { ErrorMessage = "זמן הלמידה היומי חייב להיות בין 15 ל-720 דקות" };

        var db = await _dbs.GetConnectionAsync();
        var exists = await db.Table<User>().Where(u => u.Username == user.Username).CountAsync() > 0;
        if (exists)
            return new AuthResult { ErrorMessage = "שם המשתמש כבר תפוס" };

        user.Password = PasswordHasher.Hash(password);
        user.Role = UserRoles.Registered;
        user.CreatedAt = DateTime.Now;
        await db.InsertAsync(user);

        AppSession.CurrentUser = user;
        return new AuthResult { IsSuccess = true, AuthenticatedUser = user };
    }

    /// <summary>כניסה כאורח – משתמש זמני בזיכרון בלבד (Id = 0), לא נשמר ב-DB.</summary>
    public void ContinueAsGuest()
    {
        AppSession.CurrentUser = new User
        {
            Id = 0,
            Username = "guest",
            FirstName = "אורח",
            Role = UserRoles.Guest
        };
    }
}
