using MyFinalProject.ViewModels;

namespace MyFinalProject.Views;

public partial class SubjectsPage : ContentPage
{
    private readonly SubjectsViewModel _vm;

    public SubjectsPage(SubjectsViewModel vm)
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
