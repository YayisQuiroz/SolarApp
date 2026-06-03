using SolarApp.Models;

namespace SolarApp.Services
{
    public interface ICatalogoService
    {
        /// <summary>Devuelve todos los productos disponibles.</summary>
        Task<List<Producto>> ObtenerProductosAsync();

        /// <summary>Devuelve los productos filtrados por categoría.</summary>
        Task<List<Producto>> ObtenerPorCategoriaAsync(Guid categoriaId);

        /// <summary>Busca productos cuyo nombre o marca contenga el texto.</summary>
        Task<List<Producto>> BuscarAsync(string texto);

        /// <summary>Devuelve el detalle completo de un producto.</summary>
        Task<Producto?> ObtenerProductoAsync(Guid productoId);

        /// <summary>Devuelve todas las categorías disponibles.</summary>
        Task<List<Categoria>> ObtenerCategoriasAsync();

        /// <summary>Devuelve los productos destacados para el banner de inicio.</summary>
        Task<List<Producto>> ObtenerDestacadosAsync();

        /// <summary>Devuelve las ofertas MSI activas.</summary>
        Task<List<OfertaMSI>> ObtenerOfertasMSIAsync();

        /// <summary>Devuelve los descuentos activos.</summary>
        Task<List<Descuento>> ObtenerDescuentosAsync();
    }
}
