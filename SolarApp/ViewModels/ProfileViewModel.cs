using SolarApp.Services;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly IAuthService     _authService;
        private readonly IClienteService  _clienteService;
        private readonly ICreditoService  _creditoService;

        // ── Datos del usuario ─────────────────────────────────────────────────────
        private string _userName = string.Empty;
        public string UserName
        {
            get => _userName;
            set { SetProperty(ref _userName, value); OnPropertyChanged(nameof(UserInitials)); }
        }

        private string _userEmail = string.Empty;
        public string UserEmail
        {
            get => _userEmail;
            set => SetProperty(ref _userEmail, value);
        }

        // Iniciales del avatar: "Carlos Ramírez" → "CR"
        public string UserInitials => string.IsNullOrWhiteSpace(UserName)
            ? "?"
            : string.Concat(UserName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                    .Take(2)
                                    .Select(p => p[0].ToString().ToUpper()));

        // ── Crédito ───────────────────────────────────────────────────────────────
        private decimal _availableCredit;
        public decimal AvailableCredit
        {
            get => _availableCredit;
            set { SetProperty(ref _availableCredit, value); OnPropertyChanged(nameof(CreditBarWidth)); }
        }

        private decimal _usedCredit;
        public decimal UsedCredit
        {
            get => _usedCredit;
            set => SetProperty(ref _usedCredit, value);
        }

        private decimal _totalCredit;
        public decimal TotalCredit
        {
            get => _totalCredit;
            set { SetProperty(ref _totalCredit, value); OnPropertyChanged(nameof(CreditBarWidth)); }
        }

        private decimal _interestRate;
        public decimal InterestRate
        {
            get => _interestRate;
            set => SetProperty(ref _interestRate, value);
        }

        private bool _hasGoodHistory;
        public bool HasGoodHistory
        {
            get => _hasGoodHistory;
            set => SetProperty(ref _hasGoodHistory, value);
        }

        // Ancho de la barra de crédito: proporción usada sobre 200px máximo visual
        public double CreditBarWidth => TotalCredit > 0
            ? (double)(UsedCredit / TotalCredit) * 200.0
            : 0;

        // ── Comandos ──────────────────────────────────────────────────────────────
        public ICommand LoadCommand         { get; }
        public ICommand GoToOrdersCommand   { get; }
        public ICommand GoToCreditCommand   { get; }
        public ICommand LogoutCommand       { get; }
        public ICommand GoBackCommand       { get; }

        public ProfileViewModel(IAuthService    authService,
                                IClienteService clienteService,
                                ICreditoService creditoService)
        {
            _authService    = authService;
            _clienteService = clienteService;
            _creditoService = creditoService;
            Title = "Mi Perfil";

            LoadCommand       = CreateCommand(LoadAsync);
            GoToOrdersCommand = CreateCommand(() => GoToAsync("///PurchaseHistoryPage"));
            GoToCreditCommand = CreateCommand(() => GoToAsync("CreditPage"));
            LogoutCommand     = CreateCommand(LogoutAsync);
            GoBackCommand     = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync()
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;

            IsBusy = true;
            ClearError();
            try
            {
                // Perfil
                var perfil = await _clienteService.ObtenerPerfilAsync(cliente.Id);
                if (perfil is not null)
                {
                    UserName  = $"{perfil.Nombre} {perfil.Apellido}".Trim();
                    UserEmail = perfil.Correo;
                }

                // Crédito
                var credito = await _creditoService.ObtenerCreditoAsync(cliente.Id);
                if (credito is not null)
                {
                    TotalCredit     = credito.LimiteCredito;
                    AvailableCredit = credito.SaldoActual;
                    UsedCredit      = credito.LimiteCredito - credito.SaldoActual;
                    InterestRate    = credito.TasaInteresAnual * 100;   // 0.10 → 10
                    HasGoodHistory  = credito.BuenHistorial;
                }
            }
            catch (Exception ex)
            {
                SetError(ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LogoutAsync()
        {
            await _authService.CerrarSesionAsync();
            await GoToAsync("///SplashPage");
        }
    }
}
