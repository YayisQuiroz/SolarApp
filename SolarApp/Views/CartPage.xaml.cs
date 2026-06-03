using SolarApp.ViewModels;
namespace SolarApp.Views;
public partial class CartPage : ContentPage
{
    public CartPage(CartViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CartViewModel vm)
            vm.LoadCommand.Execute(null);
    }
}
