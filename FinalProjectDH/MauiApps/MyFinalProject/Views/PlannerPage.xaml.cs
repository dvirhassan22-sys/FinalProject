using MyFinalProject.ViewModels;

namespace MyFinalProject.Views;

public partial class PlannerPage : ContentPage
{
    private readonly PlannerViewModel _vm;

    public PlannerPage(PlannerViewModel vm)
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
