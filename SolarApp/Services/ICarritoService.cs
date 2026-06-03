using SolarApp.Models;

namespace SolarApp.Services
{
    public interface ICarritoService
    {
        /// <summary>Devuelve el carrito activo del cliente.</summary>
        Task<Carrito> ObtenerCarritoAsync(Guid clienteId);

        /// <summary>Agrega un producto al carrito. Si ya existe, incrementa la cantidad.</summary>
        Task AgregarItemAsync(Guid clienteId, Producto producto, int cantidad = 1);

        /// <summary>Elimina un item del carrito por su ProductoId.</summary>
        Task EliminarItemAsync(Guid clienteId, Guid productoId);

        /// <summary>Actualiza la cantidad de un item existente.</summary>
        Task ActualizarCantidadAsync(Guid clienteId, Guid productoId, int nuevaCantidad);

        /// <summary>Vacía el carrito completo del cliente.</summary>
        Task VaciarCarritoAsync(Guid clienteId);

        /// <summary>
        /// Calcula el total con descuentos aplicados:
        /// - 5% si algún item es de Electrónica
        /// - 10% adicional si el subtotal supera $10,000 MXN
        /// </summary>
        Task<(decimal Subtotal, decimal DescuentoElectronica,
              decimal DescuentoCompraGrande, decimal Total)> CalcularTotalesAsync(Guid clienteId);

        /// <summary>Devuelve el número total de items en el carrito.</summary>
        Task<int> ObtenerCantidadItemsAsync(Guid clienteId);
    }
}
