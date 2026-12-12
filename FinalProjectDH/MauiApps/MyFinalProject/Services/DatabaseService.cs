using SQLite;
using MyFinalProject.Models;

namespace MyFinalProject.Services;

/// <summary>
/// יוצר את מסד הנתונים SQLite ואת הטבלאות (Code-First) ומספק חיבור לשאר ה-Services.
/// </summary>
public class DatabaseService
{
    public const string AdminUsername = "admin";
    public const string AdminPassword = "Admin123";

    private SQLiteAsyncConnection? _db;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_db != null) return _db;

        await _lock.WaitAsync();
        try
        {
            if (_db != null) return _db;

            var path = Path.Combine(FileSystem.AppDataDirectory, "focusup.db3");
            var db = new SQLiteAsyncConnection(path);

            await db.CreateTableAsync<User>();
            await db.CreateTableAsync<Subject>();
            await db.CreateTableAsync<StudyTask>();
            await db.CreateTableAsync<StudySession>();

            await SeedAdminAsync(db);
            _db = db;
            return db;
        }
        finally
        {
            _lock.Release();
        }
    }

    // יוצר משתמש מנהל ברירת מחדל אם אין אף מנהל במערכת
    private static async Task SeedAdminAsync(SQLiteAsyncConnection db)
    {
        var hasAdmin = await db.Table<User>().Where(u => u.Role == UserRoles.Admin).CountAsync() > 0;
        if (hasAdmin) return;

        await db.InsertAsync(new User
        {
            Username = AdminUsername,
            Password = PasswordHasher.Hash(AdminPassword),
            FirstName = "מנהל",
            LastName = "מערכת",
            Email = "admin@focusup.app",
            Role = UserRoles.Admin
        });
    }
}
