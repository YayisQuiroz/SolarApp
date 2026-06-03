using SolarApp.Models;
using SolarApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    // DTO que espera la lista de movimientos en CreditPage.xaml
    public class MovimientoCredito
    {
        public string Icon          { get; set; } = "💳";
        public string IconBgColor   { get; set; } = "#F0F4F8";
        public string Title         { get; set; } = string.Empty;
        public string DateText      { get; set; } = string.Empty;
        public string AmountText    { get; set; } = string.Empty;
        public string AmountColor   { get; set; } = "#333333";
        public string StatusLabel   { get; set; } = string.Empty;
        public string StatusBgColor { get; set; } = "#E8F5E9";
        public string StatusTextColor { get; set; } = "#2E7D32";
    }

    public class CreditViewModel : BaseViewModel
    {
        private readonly ICreditoService _creditoService;
        private readonly IAuthService    _authService;

        // FIX: propiedades renombradas para coincidir con CreditPage.xaml
        // (AvailableCredit, TotalCredit, UsedCredit, InterestRate, HasGoodHistory)
        private decimal _availableCredit;
        public decimal AvailableCredit { get => _availableCredit; set => SetProperty(ref _availableCredit, value); }

        private decimal _totalCredit;
        public decimal TotalCredit { get => _totalCredit; set => SetProperty(ref _totalCredit, value); }

        private decimal _usedCredit;
        public decimal UsedCredit { get => _usedCredit; set => SetProperty(ref _usedCredit, value); }

        private decimal _interestRate;
        public decimal InterestRate { get => _interestRate; set => SetProperty(ref _interestRate, value); }

        private bool _hasGoodHistory;
        public bool HasGoodHistory { get => _hasGoodHistory; set => SetProperty(ref _hasGoodHistory, value); }

        // FIX: Movements en lugar de Historial (XAML: ItemsSource="{Binding Movements}")
        public ObservableCollection<MovimientoCredito> Movements { get; } = [];

        public ICommand LoadCommand   { get; }
        public ICommand GoBackCommand { get; }

        public CreditViewModel(ICreditoService creditoService, IAuthService authService)
        {
            _creditoService = creditoService;
            _authService    = authService;
            Title = "Mi Crédito";

            LoadCommand   = CreateCommand(LoadAsync);
            GoBackCommand = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync()
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;
            IsBusy = true;
            try
            {
                var credito = await _creditoService.ObtenerCreditoAsync(cliente.Id);
                if (credito is not null)
                {
                    TotalCredit     = credito.LimiteCredito;
                    AvailableCredit = credito.SaldoActual;
                    UsedCredit      = credito.LimiteCredito - credito.SaldoActual;
                    InterestRate    = credito.TasaInteresAnual * 100; // 0.10 → 10
                    HasGoodHistory  = credito.BuenHistorial;
                }

                var historial = await _creditoService.ObtenerHistorialAsync(cliente.Id);
                Movements.Clear();
                foreach (var h in historial)
                {
                    bool esCargo = h.Monto > 0;
                    Movements.Add(new MovimientoCredito
                    {
                        Icon          = esCargo ? "🛒" : "💰",
                        IconBgColor   = esCargo ? "#FFF3E0" : "#E8F5E9",
                        Title         = h.Concepto,
                        DateText      = h.FechaMovimiento.ToString("dd MMM yyyy"),
                        AmountText    = esCargo ? $"+${h.Monto:N0}" : $"−${Math.Abs(h.Monto):N0}",
                        AmountColor   = esCargo ? "#C62828" : "#2E7D32",
                        StatusLabel   = esCargo ? "Cargo" : "Pago",
                        StatusBgColor = esCargo ? "#FFEBEE" : "#E8F5E9",
                        StatusTextColor = esCargo ? "#C62828" : "#2E7D32"
                    });
                }
            }
            finally { IsBusy = false; }
        }
    }
}
