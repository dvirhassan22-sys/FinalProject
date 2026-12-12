namespace MyFinalProject.Models;

/// <summary>צבע לבחירה ב-Picker בעת יצירת מקצוע. לא נשמר ב-DB.</summary>
public class ColorOption
{
    public string Name { get; set; } = string.Empty;
    public string Hex { get; set; } = "#512BD4";

    public static List<ColorOption> GetAll() => new()
    {
        new() { Name = "סגול",   Hex = "#512BD4" },
        new() { Name = "כחול",   Hex = "#1E88E5" },
        new() { Name = "ירוק",   Hex = "#43A047" },
        new() { Name = "כתום",   Hex = "#FB8C00" },
        new() { Name = "אדום",   Hex = "#E53935" },
        new() { Name = "ורוד",   Hex = "#D81B60" },
        new() { Name = "טורקיז", Hex = "#00ACC1" }
    };
}
