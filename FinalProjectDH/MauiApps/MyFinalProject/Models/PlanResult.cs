namespace MyFinalProject.Models;

/// <summary>תוצאת ה-Smart Planner: התוכנית המוצעת + אזהרות. לא נשמר ב-DB.</summary>
public class PlanResult
{
    public List<PlanEntry> Entries { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public int DailyMinutes { get; set; }
    public int TotalPlannedMinutes => Entries.Sum(e => e.Minutes);
    public bool IsFeasible => Warnings.Count == 0;
}
