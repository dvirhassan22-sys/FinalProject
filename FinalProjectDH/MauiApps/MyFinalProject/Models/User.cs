using SQLite;

namespace MyFinalProject.Models;

/// <summary>
/// ישות טבלאית – משתמשי האפליקציה.
/// שלוש רמות הרשאה: אורח (Guest), רשום (Registered), מנהל (Admin).
/// </summary>
[Table("Users")]
public class User
{
    // מפתח ראשי שגדל אוטומטית
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // שם משתמש ייחודי – אסור שיהיו שני משתמשים עם אותו שם
    [Unique, NotNull]
    public string Username { get; set; } = string.Empty;

    [NotNull]
    public string Password { get; set; } = string.Empty;

    // --- פרטים אישיים ---
    [NotNull]
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    [Indexed]
    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    // תפקיד: Guest / Registered / Admin (ראו UserRoles)
    [Indexed, NotNull]
    public string Role { get; set; } = UserRoles.Registered;

    // זמן פנוי ללמידה ביום (בדקות) – נתון בסיסי עבור ה-Smart Planner
    public int DailyStudyMinutes { get; set; } = 120;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // --- מאפיינים מחושבים לתצוגה בלבד ---
    [Ignore]
    public string FullName => $"{FirstName} {LastName}".Trim();

    [Ignore]
    public bool IsAdmin => Role == UserRoles.Admin;
}
