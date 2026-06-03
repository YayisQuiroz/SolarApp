using SolarApp.ViewModels;
namespace SolarApp.Views;
public partial class PurchaseHistoryPage : ContentPage
{
    public PurchaseHistoryPage(PurchaseHistoryViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PurchaseHistoryViewModel vm)
            vm.LoadCommand.Execute(null);
    }
}
