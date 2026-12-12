using MyFinalProject.ViewModels;

namespace MyFinalProject.Views;

public partial class TasksPage : ContentPage
{
    private readonly TasksPageViewModel _vm;

    public TasksPage(TasksPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
