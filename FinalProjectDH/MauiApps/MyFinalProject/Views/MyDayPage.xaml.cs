using MyFinalProject.ViewModels;

namespace MyFinalProject.Views;

public partial class MyDayPage : ContentPage
{
    private readonly MyDayViewModel _vm;

    public MyDayPage(MyDayViewModel vm)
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
