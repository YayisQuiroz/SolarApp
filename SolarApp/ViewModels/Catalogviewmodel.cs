using System;
using System.Collections.Generic;
using System.Text;
using SolarApp.Models;
using SolarApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SolarApp.ViewModels
{
    public class CatalogViewModel : BaseViewModel
    {
        private readonly ICatalogoService _catalogoService;
        private readonly IAuthService _authService;

        // ── Colecciones ───────────────────────────────────────────────────────────
        public ObservableCollection<Producto> Products { get; } = [];
        public ObservableCollection<Categoria> Categories { get; } = [];

        private List<Producto> _allProducts = [];

        // ── Búsqueda ──────────────────────────────────────────────────────────────
        private string _searchQuery = string.Empty;
        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                SetProperty(ref _searchQuery, value);
                FilterProducts();
            }
        }

        // ── Categoría seleccionada ────────────────────────────────────────────────
        private Categoria? _selectedCategory;
        public Categoria? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                SetProperty(ref _selectedCategory, value);
                FilterProducts();
            }
        }

        // ── Resultado count ───────────────────────────────────────────────────────
        private int _resultCount;
        public int ResultCount
        {
            get => _resultCount;
            set => SetProperty(ref _resultCount, value);
        }

        // ── Filtros activos (chips) ───────────────────────────────────────────────
        public ObservableCollection<FilterChip> ActiveFilters { get; } = [];

        private bool _soloConDescuento;
        public bool SoloConDescuento
        {
            get => _soloConDescuento;
            set { SetProperty(ref _soloConDescuento, value); FilterProducts(); }
        }

        private bool _soloConMSI;
        public bool SoloConMSI
        {
            get => _soloConMSI;
            set { SetProperty(ref _soloConMSI, value); FilterProducts(); }
        }

        // ── Modo invitado ─────────────────────────────────────────────────────────
        public bool IsGuest => !_authService.EstaAutenticado;

        // ── Comandos ──────────────────────────────────────────────────────────────
        public ICommand LoadCommand { get; }
        public ICommand SelectCategoryCommand { get; }
        public ICommand OpenProductCommand { get; }
        public ICommand OpenFilterCommand { get; }
        public ICommand GoBackCommand { get; }

        public CatalogViewModel(ICatalogoService catalogoService, IAuthService authService)
        {
            _catalogoService = catalogoService;
            _authService = authService;
            Title = "Catálogo";

            LoadCommand = CreateCommand(LoadAsync);
            SelectCategoryCommand = CreateCommand<Categoria>(SelectCategoryAsync);
            OpenProductCommand = CreateCommand<Producto>(OpenProductAsync);
            OpenFilterCommand = CreateCommand(OpenFilterAsync);
            GoBackCommand = CreateCommand(GoBackAsync);
        }

        private async Task LoadAsync()
        {
            IsBusy = true;
            try
            {
                var cats = await _catalogoService.ObtenerCategoriasAsync();
                Categories.Clear();
                // Categoría "Todos"
                Categories.Add(new Categoria { Nombre = "Todos" });
                foreach (var c in cats) Categories.Add(c);

                _allProducts = await _catalogoService.ObtenerProductosAsync();
                FilterProducts();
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

        private Task SelectCategoryAsync(Categoria cat)
        {
            SelectedCategory = cat.Nombre == "Todos" ? null : cat;
            return Task.CompletedTask;
        }

        private void FilterProducts()
        {
            var filtered = _allProducts.AsEnumerable();

            if (SelectedCategory is not null)
                filtered = filtered.Where(p =>
                    p.Categoria.Id == SelectedCategory.Id);

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                var q = SearchQuery.ToLower();
                filtered = filtered.Where(p =>
                    p.Nombre.ToLower().Contains(q) ||
                    p.Marca.ToLower().Contains(q));
            }

            if (SoloConDescuento)
                filtered = filtered.Where(p => p.PorcentajeDescuento > 0);

            if (SoloConMSI)
                filtered = filtered.Where(p => p.TieneMSI);

            Products.Clear();
            foreach (var p in filtered) Products.Add(p);
            ResultCount = Products.Count;
        }

        private async Task OpenProductAsync(Producto producto)
        {
            await GoToAsync($"ProductDetailPage?productoId={producto.Id}");
        }

        private Task OpenFilterAsync()
        {
            // Se puede expandir con un BottomSheet de filtros
            return Task.CompletedTask;
        }
    }

    public class FilterChip
    {
        public string Label { get; set; } = string.Empty;
    }
}
