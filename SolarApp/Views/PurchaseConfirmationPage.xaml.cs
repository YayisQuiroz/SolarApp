using SolarApp.ViewModels;
namespace SolarApp.Views;

public partial class PurchaseConfirmationPage : ContentPage
{
    public PurchaseConfirmationPage(PurchaseConfirmationViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PurchaseConfirmationViewModel vm)
            vm.GenerarNumeroPedido();
    }
}
