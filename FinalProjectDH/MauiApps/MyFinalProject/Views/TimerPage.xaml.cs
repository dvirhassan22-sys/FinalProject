using MyFinalProject.ViewModels;

namespace MyFinalProject.Views;

public partial class TimerPage : ContentPage
{
    private readonly FocusTimerViewModel _vm;

    public TimerPage(FocusTimerViewModel vm)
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
