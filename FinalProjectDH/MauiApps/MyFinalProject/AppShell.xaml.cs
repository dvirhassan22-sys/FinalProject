using MyFinalProject.Views;

namespace MyFinalProject
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // מסכים שנפתחים מעל הטאבים (ניווט עם כפתור חזרה)
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(AddTaskPage), typeof(AddTaskPage));
            Routing.RegisterRoute(nameof(SubjectsPage), typeof(SubjectsPage));
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
        }
    }
}
