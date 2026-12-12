namespace MyFinalProject.Models;

/// <summary>
/// קבועים לשלוש רמות ההרשאה באפליקציה.
/// אורח אינו נשמר ב-DB (AppSession.CurrentUser == null או Role == Guest).
/// </summary>
public static class UserRoles
{
    public const string Guest = "Guest";
    public const string Registered = "Registered";
    public const string Admin = "Admin";
}
