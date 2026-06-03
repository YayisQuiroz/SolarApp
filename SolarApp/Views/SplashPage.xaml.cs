using SolarApp.ViewModels;
namespace SolarApp.Views;
public partial class SplashPage : ContentPage
{
    public SplashPage(SplashViewModel vm) { InitializeComponent(); BindingContext = vm; }
}
