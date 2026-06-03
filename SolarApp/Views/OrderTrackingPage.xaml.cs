using SolarApp.ViewModels;
namespace SolarApp.Views;
public partial class OrderTrackingPage : ContentPage
{
    public OrderTrackingPage(OrderTrackingViewModel vm) { InitializeComponent(); BindingContext = vm; }
}
