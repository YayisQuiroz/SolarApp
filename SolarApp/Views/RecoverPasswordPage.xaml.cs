using SolarApp.ViewModels;
namespace SolarApp.Views;
public partial class RecoverPasswordPage : ContentPage
{
    public RecoverPasswordPage(RecoverPasswordViewModel vm) { InitializeComponent(); BindingContext = vm; }
}
