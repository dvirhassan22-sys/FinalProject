using MyFinalProject.ViewModels;

namespace MyFinalProject.Views;

public partial class AddTaskPage : ContentPage
{
    private readonly AddTaskViewModel _vm;

    public AddTaskPage(AddTaskViewModel vm)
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
