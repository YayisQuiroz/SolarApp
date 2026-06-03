using SolarApp.Models;
using SolarApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    public class CheckoutViewModel : BaseViewModel
    {
        private readonly ICarritoService _carritoService;
        private readonly IClienteService _clienteService;
        private readonly IAuthService    _authService;

        // ── Dirección ──────────────────────────────────────────────────────────
        // FIX: renombrado para coincidir con el XAML (Street, City, ZipCode, State)
        private string _street = string.Empty;
        public string Street { get => _street; set => SetProperty(ref _street, value); }

        private string _city = string.Empty;
        public string City { get => _city; set => SetProperty(ref _city, value); }

        private string _zipCode = string.Empty;
        public string ZipCode { get => _zipCode; set => SetProperty(ref _zipCode, value); }

        private string _state = string.Empty;
        public string State { get => _state; set => SetProperty(ref _state, value); }

        // ── Resumen ────────────────────────────────────────────────────────────
        private decimal _total;
        public decimal Total { get => _total; set => SetProperty(ref _total, value); }

        // FIX: ItemCount requerido por el XAML
        private int _itemCount;
        public int ItemCount { get => _itemCount; set => SetProperty(ref _itemCount, value); }

        public ObservableCollection<ItemCarrito> Items { get; } = [];

        // ── Comandos ───────────────────────────────────────────────────────────
        public ICommand LoadCommand         { get; }
        // FIX: GoToPaymentCommand en lugar de SiguienteCommand (XAML: GoToPaymentCommand)
        public ICommand GoToPaymentCommand  { get; }
        public ICommand GoBackCommand       { get; }

        public CheckoutViewModel(ICarritoService carritoService,
                                 IClienteService clienteService,
                                 IAuthService    authService)
        {
            _carritoService = carritoService;
            _clienteService = clienteService;
            _authService    = authService;
            Title = "Checkout";

            LoadCommand        = CreateCommand(LoadAsync);
            GoToPaymentCommand = CreateCommand(GoToPaymentAsync);
            GoBackCommand      = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync()
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;

            // Pre-llenar dirección
            var dirs = await _clienteService.ObtenerDireccionesAsync(cliente.Id);
            if (dirs.Count > 0)
            {
                var d = dirs[0];
                Street  = $"{d.Calle} {d.Numero}".Trim();
                City    = d.Ciudad;
                ZipCode = d.CodigoPostal;
                State   = d.Estado;
            }

            var carrito = await _carritoService.ObtenerCarritoAsync(cliente.Id);
            Items.Clear();
            foreach (var item in carrito.Items) Items.Add(item);

            var (_, _, _, total) = await _carritoService.CalcularTotalesAsync(cliente.Id);
            Total     = total;
            ItemCount = Items.Count;
        }

        private Task GoToPaymentAsync()
            // Demo: navega directo sin validar sesión
            => GoToAsync("PaymentPage");
    }
}
