using Microsoft.Maui.Controls;
using SolarApp.Models;
using System.Windows.Input;

namespace SolarApp.Controls
{
    public partial class ProductCard : Border
    {
        // ── Bindable: Producto ────────────────────────────────────────────────────
        public static readonly BindableProperty ProductoProperty =
            BindableProperty.Create(
                nameof(Producto),
                typeof(Producto),
                typeof(ProductCard),
                null);

        // ── Bindable: TapCommand (navega al detalle) ──────────────────────────────
        public static readonly BindableProperty TapCommandProperty =
            BindableProperty.Create(
                nameof(TapCommand),
                typeof(ICommand),
                typeof(ProductCard),
                null);

        // ── Bindable: AddToCartCommand (agrega al carrito) ────────────────────────
        public static readonly BindableProperty AddToCartCommandProperty =
            BindableProperty.Create(
                nameof(AddToCartCommand),
                typeof(ICommand),
                typeof(ProductCard),
                null);

        // ── Propiedades públicas ──────────────────────────────────────────────────

        /// <summary>
        /// Objeto Producto (SolarApp.Models). El Grid interno usa este objeto
        /// como BindingContext para resolver sus propiedades directamente.
        /// </summary>
        public Producto? Producto
        {
            get => (Producto?)GetValue(ProductoProperty);
            set => SetValue(ProductoProperty, value);
        }

        /// <summary>
        /// Comando ejecutado al tocar la tarjeta.
        /// Recibe el objeto Producto completo como parámetro.
        /// </summary>
        public ICommand? TapCommand
        {
            get => (ICommand?)GetValue(TapCommandProperty);
            set => SetValue(TapCommandProperty, value);
        }

        /// <summary>
        /// Comando ejecutado al tocar el botón "+".
        /// Recibe el objeto Producto completo como parámetro.
        /// </summary>
        public ICommand? AddToCartCommand
        {
            get => (ICommand?)GetValue(AddToCartCommandProperty);
            set => SetValue(AddToCartCommandProperty, value);
        }

        // ── Constructor ───────────────────────────────────────────────────────────
        public ProductCard()
        {
            InitializeComponent();
        }
    }
}
