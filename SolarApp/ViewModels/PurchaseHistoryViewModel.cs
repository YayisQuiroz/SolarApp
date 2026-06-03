using SolarApp.Models;
using SolarApp.Services;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    // FIX: DTO que expone las propiedades que PurchaseHistoryPage.xaml espera:
    // OrderNumber, StatusLabel, StatusBgColor, StatusTextColor, ItemsSummary,
    // IsActive, IsDelivered, ProgressWidth, CurrentStepLabel, EstimatedDelivery, DateText
    public class PedidoUI
    {
        private readonly Pedido _pedido;

        public PedidoUI(Pedido pedido) => _pedido = pedido;

        public Guid   Id          => _pedido.Id;
        public string OrderNumber => _pedido.NumeroPedido;

        public string StatusLabel => _pedido.Estado switch
        {
            EstadoOrden.Pendiente   => "Pendiente",
            EstadoOrden.Pagada      => "Pagado",
            EstadoOrden.Procesando  => "Procesando",
            EstadoOrden.Enviada     => "En camino",
            EstadoOrden.Entregada   => "Entregado",
            EstadoOrden.Cancelada   => "Cancelado",
            _                       => "Desconocido"
        };

        public string StatusBgColor => _pedido.Estado switch
        {
            EstadoOrden.Entregada => "#E8F5E9",
            EstadoOrden.Cancelada => "#FFEBEE",
            _                     => "#FFF3E0"
        };

        public string StatusTextColor => _pedido.Estado switch
        {
            EstadoOrden.Entregada => "#2E7D32",
            EstadoOrden.Cancelada => "#C62828",
            _                     => "#E65100"
        };

        public string ItemsSummary => _pedido.Productos.Count == 1
            ? _pedido.Productos[0].NombreProducto
            : $"{_pedido.Productos.Count} artículos — ${_pedido.Total:N0}";

        public bool IsActive    => _pedido.Estado != EstadoOrden.Entregada
                                && _pedido.Estado != EstadoOrden.Cancelada;
        public bool IsDelivered => _pedido.Estado == EstadoOrden.Entregada;

        public double ProgressWidth => _pedido.Estado switch
        {
            EstadoOrden.Procesando => 60,
            EstadoOrden.Enviada    => 130,
            EstadoOrden.Entregada  => 200,
            _                      => 20
        };

        public string CurrentStepLabel => _pedido.Estado switch
        {
            EstadoOrden.Procesando => "Preparando",
            EstadoOrden.Enviada    => "En camino",
            _                      => StatusLabel
        };

        public string EstimatedDelivery => _pedido.FechaCompra.AddDays(5)
            .ToString("d 'de' MMMM", new CultureInfo("es-MX"));

        public string DateText => _pedido.FechaCompra
            .ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("es-MX"));
    }

    public class PurchaseHistoryViewModel : BaseViewModel
    {
        private readonly IOrdenService _ordenService;
        private readonly IAuthService  _authService;

        // FIX: colección de PedidoUI (no Pedido) para que el XAML resuelva los bindings
        public ObservableCollection<PedidoUI> Orders { get; } = [];

        private bool _sinPedidos;
        public bool SinPedidos { get => _sinPedidos; set => SetProperty(ref _sinPedidos, value); }

        private bool _mostrarActivos = true;
        public bool MostrarActivos { get => _mostrarActivos; set => SetProperty(ref _mostrarActivos, value); }

        public ICommand LoadCommand        { get; }
        public ICommand ShowActiveCommand  { get; }
        public ICommand ShowHistoryCommand { get; }
        public ICommand OpenOrderCommand   { get; }
        public ICommand GoBackCommand      { get; }

        public PurchaseHistoryViewModel(IOrdenService ordenService, IAuthService authService)
        {
            _ordenService = ordenService;
            _authService  = authService;
            Title = "Mis Pedidos";

            LoadCommand        = CreateCommand(LoadAsync);
            ShowActiveCommand  = CreateCommand(ShowActiveAsync);
            ShowHistoryCommand = CreateCommand(ShowHistoryAsync);
            OpenOrderCommand   = CreateCommand<PedidoUI>(OpenOrderAsync);
            GoBackCommand      = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync()
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;

            IsBusy = true;
            ClearError();
            try
            {
                List<Pedido> pedidos = MostrarActivos
                    ? await _ordenService.ObtenerPedidosActivosAsync(cliente.Id)
                    : await _ordenService.ObtenerPedidosAsync(cliente.Id);

                Orders.Clear();
                foreach (var p in pedidos) Orders.Add(new PedidoUI(p));
                SinPedidos = Orders.Count == 0;
            }
            catch (Exception ex) { SetError(ex.Message); }
            finally { IsBusy = false; }
        }

        private async Task ShowActiveAsync()  { MostrarActivos = true;  await LoadAsync(); }
        private async Task ShowHistoryAsync() { MostrarActivos = false; await LoadAsync(); }

        private Task OpenOrderAsync(PedidoUI pedido) =>
            GoToAsync($"OrderTrackingPage?pedidoId={pedido.Id}");
    }
}
