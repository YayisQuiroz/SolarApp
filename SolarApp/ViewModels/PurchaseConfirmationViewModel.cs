using SolarApp.Services;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    // FIX: sin [QueryProperty] — la página es Tab en el AppShell, no ruta modal.
    // Los Tabs no reciben parámetros en la URL.
    public class PurchaseConfirmationViewModel : BaseViewModel
    {
        // Número de pedido generado al entrar a la pantalla
        private string _orderNumber = string.Empty;
        public string OrderNumber { get => _orderNumber; set => SetProperty(ref _orderNumber, value); }

        // Propiedades que PurchaseConfirmationPage.xaml necesita
        public string Total            => "—";
        public string PaymentMethod    => "Tarjeta de crédito";
        public string EstimatedDelivery => DateTime.Now.AddDays(3)
            .ToString("dddd d 'de' MMMM", new System.Globalization.CultureInfo("es-MX"));
        public string DeliveryAddress  => "Dirección registrada";

        public ICommand GoToOrdersCommand { get; }
        public ICommand GoToHomeCommand   { get; }

        public PurchaseConfirmationViewModel()
        {
            Title = "¡Pedido Confirmado!";
            GoToOrdersCommand = CreateCommand(() => GoToAsync("//PurchaseHistoryPage"));
            GoToHomeCommand   = CreateCommand(() => GoToAsync("//CatalogPage"));
        }

        // Se llama desde el OnAppearing del code-behind para generar el número cada vez
        public void GenerarNumeroPedido()
        {
            OrderNumber = $"SOL-{DateTime.Now:yyyyMMddHHmm}";
        }
    }
}
