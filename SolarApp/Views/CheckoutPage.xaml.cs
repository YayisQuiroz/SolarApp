using SolarApp.ViewModels;
namespace SolarApp.Views;
public partial class CheckoutPage : ContentPage
{
    public CheckoutPage(CheckoutViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CheckoutViewModel vm)
            vm.LoadCommand.Execute(null);
    }
}
