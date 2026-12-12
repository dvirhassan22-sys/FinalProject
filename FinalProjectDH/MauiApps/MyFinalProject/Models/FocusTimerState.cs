namespace MyFinalProject.Models;

/// <summary>שלבי הטיימר (Pomodoro).</summary>
public enum TimerPhase
{
    Idle,
    Focus,
    ShortBreak,
    LongBreak
}

/// <summary>
/// מצב הטיימר הפעיל בזיכרון בלבד (לא נשמר ב-DB).
/// רק בסיום סשן למידה נוצר ממנו StudySession ונשמר.
/// </summary>
public class FocusTimerState
{
    public TimerPhase Phase { get; set; } = TimerPhase.Idle;
    public int SubjectId { get; set; }
    public int? StudyTaskId { get; set; }

    // הגדרות Pomodoro
    public int FocusMinutes { get; set; } = 25;
    public int BreakMinutes { get; set; } = 5;

    public int SecondsRemaining { get; set; }
    public int CompletedFocusRounds { get; set; }
    public DateTime? StartedAt { get; set; }

    public bool IsRunning => Phase != TimerPhase.Idle;

    // טקסט להצגה בפורמט mm:ss
    public string TimeText => $"{SecondsRemaining / 60:00}:{SecondsRemaining % 60:00}";
}
