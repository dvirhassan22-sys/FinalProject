namespace MyFinalProject.Models;

/// <summary>תוצאת פעולה כללית (הוספה / עדכון / מחיקה): הצלחה + הודעת שגיאה.</summary>
public class OperationResult
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;

    public static OperationResult Ok() => new() { IsSuccess = true };
    public static OperationResult Fail(string message) => new() { IsSuccess = false, ErrorMessage = message };
}
