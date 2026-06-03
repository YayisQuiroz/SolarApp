using SolarApp.Models;
using SolarApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    public class CartViewModel : BaseViewModel
    {
        private readonly ICarritoService _carritoService;
        private readonly IAuthService    _authService;

        // FIX: renombrado Items → CartItems para coincidir con el XAML
        public ObservableCollection<ItemCarrito> CartItems { get; } = [];

        private decimal _subtotal;
        public decimal Subtotal { get => _subtotal; set => SetProperty(ref _subtotal, value); }

        // FIX: propiedades nuevas que el XAML necesita
        private decimal _electronicsDiscount;
        public decimal ElectronicsDiscount
        {
            get => _electronicsDiscount;
            set { SetProperty(ref _electronicsDiscount, value); OnPropertyChanged(nameof(HasElectronicsDiscount)); }
        }
        public bool HasElectronicsDiscount => ElectronicsDiscount > 0;

        private decimal _bigPurchaseDiscount;
        public decimal BigPurchaseDiscount
        {
            get => _bigPurchaseDiscount;
            set { SetProperty(ref _bigPurchaseDiscount, value); OnPropertyChanged(nameof(ShowBigPurchaseDiscount)); }
        }
        public bool ShowBigPurchaseDiscount => BigPurchaseDiscount > 0;

        private decimal _total;
        public decimal Total { get => _total; set => SetProperty(ref _total, value); }

        // FIX: propiedades que el XAML usa para mostrar/ocultar la lista vacía y habilitar el botón
        public bool IsEmpty    => CartItems.Count == 0;
        public bool IsNotEmpty => CartItems.Count > 0;

        // ── Comandos ────────────────────────────────────────────────────────────
        public ICommand LoadCommand            { get; }
        // FIX: renombrado EliminarItemCommand → RemoveItemCommand (XAML: RemoveItemCommand)
        public ICommand RemoveItemCommand      { get; }
        // FIX: renombrado AumentarCommand / DisminuirCommand (XAML: IncreaseQtyCommand / DecreaseQtyCommand)
        public ICommand IncreaseQtyCommand     { get; }
        public ICommand DecreaseQtyCommand     { get; }
        // FIX: renombrado ProcederPagoCommand → GoToCheckoutCommand (XAML: GoToCheckoutCommand)
        public ICommand GoToCheckoutCommand    { get; }
        // FIX: renombrado SeguirComprandoCommand → GoToCatalogCommand (XAML: GoToCatalogCommand)
        public ICommand GoToCatalogCommand     { get; }
        // FIX: ClearCartCommand requerido por el header
        public ICommand ClearCartCommand       { get; }
        public ICommand GoBackCommand          { get; }

        public CartViewModel(ICarritoService carritoService, IAuthService authService)
        {
            _carritoService = carritoService;
            _authService    = authService;
            Title = "Mi Carrito";

            LoadCommand         = CreateCommand(LoadAsync);
            RemoveItemCommand   = CreateCommand<ItemCarrito>(EliminarAsync);
            IncreaseQtyCommand  = CreateCommand<ItemCarrito>(AumentarAsync);
            DecreaseQtyCommand  = CreateCommand<ItemCarrito>(DisminuirAsync);
            GoToCheckoutCommand = CreateCommand(ProcederPagoAsync);
            GoToCatalogCommand  = CreateCommand(() => GoToAsync("//CatalogPage"));
            ClearCartCommand    = CreateCommand(VaciarCarritoAsync);
            GoBackCommand       = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync()
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;

            IsBusy = true;
            try
            {
                var carrito = await _carritoService.ObtenerCarritoAsync(cliente.Id);
                CartItems.Clear();
                foreach (var item in carrito.Items) CartItems.Add(item);
                await RefrescarTotales(cliente.Id);
                NotifyCartState();
            }
            finally { IsBusy = false; }
        }

        private async Task EliminarAsync(ItemCarrito item)
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;
            await _carritoService.EliminarItemAsync(cliente.Id, item.ProductoId);
            CartItems.Remove(item);
            await RefrescarTotales(cliente.Id);
            NotifyCartState();
        }

        private async Task AumentarAsync(ItemCarrito item)
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;
            item.Cantidad++;
            await _carritoService.ActualizarCantidadAsync(cliente.Id, item.ProductoId, item.Cantidad);
            await RefrescarTotales(cliente.Id);
        }

        private async Task DisminuirAsync(ItemCarrito item)
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;
            if (item.Cantidad <= 1) { await EliminarAsync(item); return; }
            item.Cantidad--;
            await _carritoService.ActualizarCantidadAsync(cliente.Id, item.ProductoId, item.Cantidad);
            await RefrescarTotales(cliente.Id);
        }

        private async Task VaciarCarritoAsync()
        {
            var cliente = _authService.ObtenerClienteActual();
            if (cliente is null) return;
            await _carritoService.VaciarCarritoAsync(cliente.Id);
            CartItems.Clear();
            await RefrescarTotales(cliente.Id);
            NotifyCartState();
        }

        private async Task RefrescarTotales(Guid clienteId)
        {
            var (sub, descElect, descGrande, total) = await _carritoService.CalcularTotalesAsync(clienteId);
            Subtotal           = sub;
            ElectronicsDiscount = descElect;
            BigPurchaseDiscount = descGrande;
            Total              = total;
        }

        private Task ProcederPagoAsync()
            // Demo: navega directo sin validar carrito ni sesión
            => GoToAsync("CheckoutPage");

        private void NotifyCartState()
        {
            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(IsNotEmpty));
        }
    }
}
