using SolarApp.Models;
using SolarApp.Services;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    // FIX: DTO que OrderTrackingPage.xaml espera en TrackingSteps:
    // Icon, StatusColor, LineColor, ShowLine, Title, TitleColor, DateText
    public class TrackingStep
    {
        public string Icon        { get; set; } = "📦";
        public string StatusColor { get; set; } = "#E0E0E0";
        public string LineColor   { get; set; } = "#E0E0E0";
        public bool   ShowLine    { get; set; } = true;
        public string Title       { get; set; } = string.Empty;
        public string TitleColor  { get; set; } = "#9E9E9E";
        public string DateText    { get; set; } = string.Empty;
    }

    // FIX: DTO para OrderItems en OrderTrackingPage.xaml (Description, Price)
    public class OrderItemUI
    {
        public string  Description { get; set; } = string.Empty;
        public decimal Price       { get; set; }
    }

    [QueryProperty(nameof(PedidoId), "pedidoId")]
    public class OrderTrackingViewModel : BaseViewModel
    {
        private readonly IEnvioService _envioService;
        private readonly IOrdenService _ordenService;

        private string _pedidoId = string.Empty;
        public string PedidoId
        {
            get => _pedidoId;
            set
            {
                _pedidoId = value;
                if (Guid.TryParse(value, out var id))
                    _ = LoadAsync(id);
                else
                    SetError($"ID de pedido inválido: '{value}'");
            }
        }

        // FIX: propiedades que el XAML usa (EstimatedDelivery, OrderNumber, Carrier, Total)
        private string _estimatedDelivery = string.Empty;
        public string EstimatedDelivery { get => _estimatedDelivery; set => SetProperty(ref _estimatedDelivery, value); }

        private string _orderNumber = string.Empty;
        public string OrderNumber { get => _orderNumber; set => SetProperty(ref _orderNumber, value); }

        private string _carrier = "FedEx";
        public string Carrier { get => _carrier; set => SetProperty(ref _carrier, value); }

        private decimal _total;
        public decimal Total { get => _total; set => SetProperty(ref _total, value); }

        // FIX: TrackingSteps (BindableLayout en XAML) y OrderItems (CollectionView)
        public ObservableCollection<TrackingStep> TrackingSteps { get; } = [];
        public ObservableCollection<OrderItemUI>  OrderItems    { get; } = [];

        public ICommand GoBackCommand { get; }

        public OrderTrackingViewModel(IEnvioService envioService, IOrdenService ordenService)
        {
            _envioService = envioService;
            _ordenService = ordenService;
            Title = "Rastrear Pedido";
            GoBackCommand = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync(Guid pedidoId)
        {
            IsBusy = true;
            try
            {
                var envio = await _envioService.ObtenerEnvioAsync(pedidoId);
                if (envio is not null)
                {
                    EstimatedDelivery = envio.FechaEstimadaEntrega
                        .ToString("d 'de' MMMM yyyy", new CultureInfo("es-MX"));

                    BuildTrackingSteps(envio);
                }

                var pedido = await _ordenService.ObtenerPedidoAsync(pedidoId);
                if (pedido is not null)
                {
                    OrderNumber = pedido.NumeroPedido;
                    Total       = pedido.Total;
                    OrderItems.Clear();
                    foreach (var p in pedido.Productos)
                        OrderItems.Add(new OrderItemUI
                        {
                            Description = $"{p.Cantidad}x {p.NombreProducto}",
                            Price       = p.Importe
                        });
                }
            }
            finally { IsBusy = false; }
        }

        private void BuildTrackingSteps(Envio envio)
        {
            TrackingSteps.Clear();

            var steps = new[]
            {
                (EstadoEnvio.Preparando,     "📦", "Preparando pedido"),
                (EstadoEnvio.EnTransito,     "🚚", "En camino"),
                (EstadoEnvio.IntentoEntrega, "🏠", "Intento de entrega"),
                (EstadoEnvio.Entregado,      "✅", "Entregado"),
            };

            int currentIndex = (int)envio.EstadoActual;

            for (int i = 0; i < steps.Length; i++)
            {
                var (estado, icon, title) = steps[i];
                bool done    = i <= currentIndex;
                bool current = i == currentIndex;

                var evento = envio.Eventos.FirstOrDefault(e => e.Estado == estado);
                string dateText = evento is not null
                    ? evento.Fecha.ToString("dd MMM, HH:mm", new CultureInfo("es-MX"))
                    : string.Empty;

                TrackingSteps.Add(new TrackingStep
                {
                    Icon        = icon,
                    StatusColor = done    ? "#2E7D32" : "#E0E0E0",
                    LineColor   = done    ? "#2E7D32" : "#E0E0E0",
                    ShowLine    = i < steps.Length - 1,
                    Title       = title,
                    TitleColor  = current ? "#2E7D32" : (done ? "#333333" : "#9E9E9E"),
                    DateText    = dateText
                });
            }
        }
    }
}
