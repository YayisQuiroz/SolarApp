using SolarApp.ViewModels;
namespace SolarApp.Views;
public partial class PaymentPage : ContentPage
{
    public PaymentPage(PaymentViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PaymentViewModel vm)
            vm.LoadCommand.Execute(null);
    }
}
