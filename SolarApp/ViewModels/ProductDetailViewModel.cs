using SolarApp.Models;
using SolarApp.Services;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    [QueryProperty(nameof(ProductoId), "productoId")]
    public class ProductDetailViewModel : BaseViewModel
    {
        private readonly ICatalogoService _catalogoService;
        private readonly ICarritoService  _carritoService;
        private readonly IAuthService     _authService;
        private readonly ICreditoService  _creditoService;

        // ── QueryProperty ──────────────────────────────────────────────────────
        private string _productoId = string.Empty;
        public string ProductoId
        {
            get => _productoId;
            set
            {
                _productoId = value;
                // FIX: Guid.TryParse en lugar de Guid.Parse para evitar FormatException
                if (Guid.TryParse(value, out var id))
                    _ = LoadAsync(id);
                else
                    SetError($"ID de producto inválido: '{value}'");
            }
        }

        // ── Datos del producto ─────────────────────────────────────────────────
        private Producto? _producto;

        public string ProductName  => _producto?.Nombre      ?? string.Empty;
        public string Brand        => _producto?.Marca       ?? string.Empty;
        public string Description  => _producto?.Descripcion ?? string.Empty;
        // FIX: null-conditional en Categoria?.Nombre para evitar NullReferenceException
        public string CategoryIcon => _producto?.Categoria?.Nombre ?? string.Empty;
        public decimal Price           => _producto?.Precio             ?? 0m;
        public decimal? OriginalPrice  => _producto?.PrecioOriginal;
        public int     StockCount      => _producto?.Existencia         ?? 0;
        public bool    HasDiscount     => (_producto?.PorcentajeDescuento ?? 0) > 0;
        public bool    HasMsi          => _producto?.TieneMSI            ?? false;
        public int     MsiMonths       => _producto?.MesesSinIntereses   ?? 0;

        public string DiscountLabel => HasDiscount
            ? $"-{_producto!.PorcentajeDescuento:0}% Descuento"
            : string.Empty;

        public string MsiLabel       => HasMsi ? $"{MsiMonths} MSI" : string.Empty;
        public string MsiDescription => HasMsi
            ? $"{MsiMonths} meses sin intereses con tarjeta participante"
            : string.Empty;

        public string StockText => StockCount switch
        {
            0    => "Sin existencias",
            <= 3 => $"¡Solo {StockCount} disponible{(StockCount > 1 ? "s" : "")}!",
            <= 10 => $"{StockCount} disponibles",
            _    => "En existencia"
        };

        public double  StockBarWidth        => Math.Min(StockCount * 10.0, 200.0);
        public bool    ShowBigPurchasePromo => Price >= 10_000m;

        // ── Crédito disponible ─────────────────────────────────────────────────
        private decimal _availableCredit;
        public decimal AvailableCredit
        {
            get => _availableCredit;
            set => SetProperty(ref _availableCredit, value);
        }

        // ── Cantidad ───────────────────────────────────────────────────────────
        private int _quantity = 1;
        public int Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, Math.Clamp(value, 1, StockCount > 0 ? StockCount : 1));
        }

        // ── Wishlist ───────────────────────────────────────────────────────────
        private bool _isWishlisted;
        public bool IsWishlisted
        {
            get => _isWishlisted;
            set => SetProperty(ref _isWishlisted, value);
        }

        // ── Comandos ───────────────────────────────────────────────────────────
        public ICommand AddToCartCommand      { get; }
        public ICommand IncreaseQtyCommand    { get; }
        public ICommand DecreaseQtyCommand    { get; }
        public ICommand ToggleWishlistCommand { get; }
        public ICommand GoBackCommand         { get; }

        public ProductDetailViewModel(ICatalogoService catalogoService,
                                      ICarritoService  carritoService,
                                      IAuthService     authService,
                                      ICreditoService  creditoService)
        {
            _catalogoService = catalogoService;
            _carritoService  = carritoService;
            _authService     = authService;
            _creditoService  = creditoService;

            AddToCartCommand      = CreateCommand(AddToCartAsync);
            IncreaseQtyCommand    = CreateCommand(() => { Quantity++; return Task.CompletedTask; });
            DecreaseQtyCommand    = CreateCommand(() => { Quantity--; return Task.CompletedTask; });
            ToggleWishlistCommand = CreateCommand(ToggleWishlistAsync);
            GoBackCommand         = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync(Guid id)
        {
            IsBusy = true;
            try
            {
                _producto = await _catalogoService.ObtenerProductoAsync(id);

                OnPropertyChanged(nameof(ProductName));
                OnPropertyChanged(nameof(Brand));
                OnPropertyChanged(nameof(Description));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(OriginalPrice));
                OnPropertyChanged(nameof(HasDiscount));
                OnPropertyChanged(nameof(HasMsi));
                OnPropertyChanged(nameof(DiscountLabel));
                OnPropertyChanged(nameof(MsiLabel));
                OnPropertyChanged(nameof(MsiDescription));
                OnPropertyChanged(nameof(StockText));
                OnPropertyChanged(nameof(StockCount));
                OnPropertyChanged(nameof(StockBarWidth));
                OnPropertyChanged(nameof(ShowBigPurchasePromo));
                OnPropertyChanged(nameof(CategoryIcon));

                var cliente = _authService.ObtenerClienteActual();
                if (cliente is not null)
                {
                    var credito = await _creditoService.ObtenerCreditoAsync(cliente.Id);
                    AvailableCredit = credito?.SaldoActual ?? 0m;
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

        private async Task AddToCartAsync()
        {
            if (_producto is null) return;
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) { await GoToAsync("//LoginPage"); return; }
            await _carritoService.AgregarItemAsync(cliente.Id, _producto, Quantity);
            await GoToAsync("//CartPage");
        }

        private Task ToggleWishlistAsync()
        {
            IsWishlisted = !IsWishlisted;
            return Task.CompletedTask;
        }
    }
}
