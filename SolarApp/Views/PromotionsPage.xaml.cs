using SolarApp.ViewModels;
namespace SolarApp.Views;
public partial class PromotionsPage : ContentPage
{
    public PromotionsPage(PromotionsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PromotionsViewModel vm)
            vm.LoadCommand.Execute(null);
    }
}
