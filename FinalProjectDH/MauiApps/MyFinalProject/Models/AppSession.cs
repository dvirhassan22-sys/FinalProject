namespace MyFinalProject.Models;

/// <summary>
/// שמירת מצב האפליקציה בזיכרון (RAM) בלבד – מי המשתמש המחובר כרגע.
/// אינה טבלה ב-SQLite.
/// </summary>
public static class AppSession
{
    // המשתמש המחובר כרגע (null = אורח / לא מחובר)
    public static User? CurrentUser { get; set; }

    public static bool IsLoggedIn => CurrentUser != null;

    public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == UserRoles.Admin;

    public static bool IsGuest => CurrentUser == null || CurrentUser.Role == UserRoles.Guest;

    public static void Logout() => CurrentUser = null;
}
