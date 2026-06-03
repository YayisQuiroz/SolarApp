using SolarApp.Models;
using SolarApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    // ── DTO para las reglas de descuento en la UI ─────────────────────────────
    public class DiscountRule
    {
        public string Icon          { get; set; } = string.Empty;
        public string Title         { get; set; } = string.Empty;
        public string Description   { get; set; } = string.Empty;
        public string DiscountLabel { get; set; } = string.Empty;
    }

    public class PromotionsViewModel : BaseViewModel
    {
        private readonly ICatalogoService _catalogoService;

        // ── Colecciones bound a la View ───────────────────────────────────────────
        public ObservableCollection<DiscountRule> DiscountRules { get; } = [];
        public ObservableCollection<OfertaMSI>    OfertasMSI   { get; } = [];

        // ── Comandos ──────────────────────────────────────────────────────────────
        public ICommand LoadCommand          { get; }
        public ICommand GoToCatalogCommand   { get; }
        public ICommand GoBackCommand        { get; }

        public PromotionsViewModel(ICatalogoService catalogoService)
        {
            _catalogoService = catalogoService;
            Title = "Promociones";

            LoadCommand        = CreateCommand(LoadAsync);
            GoToCatalogCommand = CreateCommand(() => GoToAsync("///CatalogPage"));
            GoBackCommand      = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync()
        {
            IsBusy = true;
            ClearError();
            try
            {
                // Ofertas MSI
                var msi = await _catalogoService.ObtenerOfertasMSIAsync();
                OfertasMSI.Clear();
                foreach (var o in msi) OfertasMSI.Add(o);

                // Reglas de descuento → convertidas al DTO que espera la View
                var descuentos = await _catalogoService.ObtenerDescuentosAsync();
                DiscountRules.Clear();

                // Regla fija: descuento electrónica 5%
                DiscountRules.Add(new DiscountRule
                {
                    Icon          = "⚡",
                    Title         = "Descuento Electrónica",
                    Description   = "Todos los productos de la categoría Electrónica tienen un 5% de descuento automático sin cupón.",
                    DiscountLabel = "−5% automático"
                });

                // Regla fija: compra grande 10%
                DiscountRules.Add(new DiscountRule
                {
                    Icon          = "🛒",
                    Title         = "Descuento Compra Grande",
                    Description   = "Al superar los $10,000 MXN en un solo pedido, obtienes un 10% adicional sobre el total.",
                    DiscountLabel = "−10% en compras $10K+"
                });

                // Descuentos dinámicos del mock
                foreach (var d in descuentos)
                {
                    var vigencia = d.Permanente
                        ? "Permanente"
                        : d.FechaFin.HasValue
                            ? $"Hasta {d.FechaFin.Value:dd MMM yyyy}"
                            : "Por tiempo limitado";

                    DiscountRules.Add(new DiscountRule
                    {
                        Icon          = "🏷",
                        Title         = d.Nombre,
                        Description   = vigencia,
                        DiscountLabel = $"−{d.Porcentaje:0}%"
                    });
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
    }
}
