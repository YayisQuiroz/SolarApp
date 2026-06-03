using SolarApp.Models;
using SolarApp.Services;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    public class PaymentViewModel : BaseViewModel
    {
        private readonly IPagoService    _pagoService;
        private readonly IOrdenService   _ordenService;
        private readonly ICarritoService _carritoService;
        private readonly IAuthService    _authService;

        private decimal _total;
        public decimal Total { get => _total; set => SetProperty(ref _total, value); }

        private string _cardHolder = string.Empty;
        public string CardHolder
        {
            get => _cardHolder;
            set { SetProperty(ref _cardHolder, value); OnPropertyChanged(nameof(CardNumberMasked)); }
        }

        private string _cardNumber = string.Empty;
        public string CardNumber
        {
            get => _cardNumber;
            set { SetProperty(ref _cardNumber, value); OnPropertyChanged(nameof(CardNumberMasked)); }
        }

        private string _cardExpiry = string.Empty;
        public string CardExpiry { get => _cardExpiry; set => SetProperty(ref _cardExpiry, value); }

        private string _cardCvv = string.Empty;
        public string CardCvv { get => _cardCvv; set => SetProperty(ref _cardCvv, value); }

        public string CardNumberMasked => CardNumber.Length >= 4
            ? $"•••• •••• •••• {CardNumber[^Math.Min(4, CardNumber.Length)..]}"
            : "•••• •••• •••• ••••";

        public decimal Monthly12 => Total > 0 ? CalcularMensual(Total, 12) : 0m;
        public decimal Monthly18 => Total > 0 ? CalcularMensual(Total, 18) : 0m;

        public string ConfirmButtonText => IsBusy ? "Procesando..." : $"Pagar ${Total:N0} →";

        public ICommand LoadCommand           { get; }
        public ICommand ConfirmPaymentCommand { get; }
        public ICommand GoBackCommand         { get; }

        public PaymentViewModel(IPagoService    pagoService,
                                IOrdenService   ordenService,
                                ICarritoService carritoService,
                                IAuthService    authService)
        {
            _pagoService    = pagoService;
            _ordenService   = ordenService;
            _carritoService = carritoService;
            _authService    = authService;
            Title = "Pago";

            LoadCommand           = CreateCommand(LoadAsync);
            ConfirmPaymentCommand = CreateCommand(PagarAsync);
            GoBackCommand         = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync()
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;
            var (_, _, _, total) = await _carritoService.CalcularTotalesAsync(cliente.Id);
            Total = total;
            OnPropertyChanged(nameof(Monthly12));
            OnPropertyChanged(nameof(Monthly18));
            OnPropertyChanged(nameof(ConfirmButtonText));
        }

        private async Task PagarAsync()
        {
            IsBusy = true;
            ClearError();
            OnPropertyChanged(nameof(ConfirmButtonText));
            try
            {
                // FIX: PurchaseConfirmationPage ahora es Tab en el AppShell.xaml
                // Los Tabs NO aceptan QueryProperty en la URL → navegar sin parámetros
                await GoToAsync("//PurchaseConfirmationPage");
            }
            catch (Exception ex) { SetError(ex.Message); }
            finally
            {
                IsBusy = false;
                OnPropertyChanged(nameof(ConfirmButtonText));
            }
        }

        private static decimal CalcularMensual(decimal monto, int meses)
        {
            double r = 0.10 / 12;
            return (decimal)((double)monto * r / (1 - Math.Pow(1 + r, -meses)));
        }
    }
}
