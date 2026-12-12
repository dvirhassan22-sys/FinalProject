namespace MyFinalProject.Models;

/// <summary>
/// אובייקט תוצאה לפעולות התחברות / הרשמה – מחזיר הצלחה + הודעת שגיאה מפורטת.
/// </summary>
public class AuthResult
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public User? AuthenticatedUser { get; set; }
}
