using Microsoft.Extensions.Logging;
using MyFinalProject.Services;
using MyFinalProject.ViewModels;
using MyFinalProject.Views;

namespace MyFinalProject
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // --- Services (שכבת הגישה לנתונים והלוגיקה) ---
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<UserService>();
            builder.Services.AddSingleton<SubjectService>();
            builder.Services.AddSingleton<TaskService>();
            builder.Services.AddSingleton<StudySessionService>();
            builder.Services.AddSingleton<StatsService>();
            builder.Services.AddSingleton<SmartPlannerService>();

            // --- ViewModels ---
            builder.Services.AddSingleton<LoginViewModel>();
            builder.Services.AddSingleton<RegisterViewModel>();
            builder.Services.AddSingleton<MyDayViewModel>();
            builder.Services.AddSingleton<TasksPageViewModel>();
            builder.Services.AddSingleton<AddTaskViewModel>();
            builder.Services.AddSingleton<SubjectsViewModel>();
            builder.Services.AddSingleton<FocusTimerViewModel>();
            builder.Services.AddSingleton<StatisticsViewModel>();
            builder.Services.AddSingleton<PlannerViewModel>();
            builder.Services.AddSingleton<AdminViewModel>();

            // --- Views ---
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<MyDayPage>();
            builder.Services.AddTransient<TasksPage>();
            builder.Services.AddTransient<AddTaskPage>();
            builder.Services.AddTransient<SubjectsPage>();
            builder.Services.AddTransient<TimerPage>();
            builder.Services.AddTransient<StatisticsPage>();
            builder.Services.AddTransient<PlannerPage>();
            builder.Services.AddTransient<AdminPage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
