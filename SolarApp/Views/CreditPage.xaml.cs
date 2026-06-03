using SolarApp.ViewModels;
namespace SolarApp.Views;
public partial class CreditPage : ContentPage
{
    public CreditPage(CreditViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CreditViewModel vm)
            vm.LoadCommand.Execute(null);
    }
}
