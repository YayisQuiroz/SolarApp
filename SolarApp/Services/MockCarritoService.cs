using SolarApp.Models;

namespace SolarApp.Services
{
    /// <summary>
    /// Implementación mock de ICarritoService.
    /// Un carrito por cliente almacenado en memoria (Dictionary estático).
    /// Aplica las reglas de descuento definidas en la interfaz.
    /// </summary>
    public class MockCarritoService : ICarritoService
    {
        // clienteId → su carrito
        private static readonly Dictionary<Guid, Carrito> _carritos = [];

        private static Carrito ObtenerOCrear(Guid clienteId)
        {
            if (!_carritos.TryGetValue(clienteId, out var carrito))
            {
                carrito = new Carrito
                {
                    Id                 = Guid.NewGuid(),
                    ClienteId          = clienteId,
                    FechaCreacion      = DateTime.Now,
                    FechaActualizacion = DateTime.Now
                };
                _carritos[clienteId] = carrito;
            }
            return carrito;
        }

        public Task<Carrito> ObtenerCarritoAsync(Guid clienteId) =>
            Task.FromResult(ObtenerOCrear(clienteId));

        public Task AgregarItemAsync(Guid clienteId, Producto producto, int cantidad = 1)
        {
            var carrito = ObtenerOCrear(clienteId);
            var item = carrito.Items.FirstOrDefault(i => i.ProductoId == producto.Id);
            if (item is not null)
                item.Cantidad += cantidad;
            else
                carrito.Items.Add(new ItemCarrito
                {
                    ProductoId      = producto.Id,
                    NombreProducto  = producto.Nombre,
                    PrecioUnitario  = producto.Precio,
                    Cantidad        = cantidad
                });
            carrito.FechaActualizacion = DateTime.Now;
            return Task.CompletedTask;
        }

        public Task EliminarItemAsync(Guid clienteId, Guid productoId)
        {
            var carrito = ObtenerOCrear(clienteId);
            carrito.Items.RemoveAll(i => i.ProductoId == productoId);
            return Task.CompletedTask;
        }

        public Task ActualizarCantidadAsync(Guid clienteId, Guid productoId, int nuevaCantidad)
        {
            var carrito = ObtenerOCrear(clienteId);
            var item = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);
            if (item is not null)
            {
                if (nuevaCantidad <= 0)
                    carrito.Items.Remove(item);
                else
                    item.Cantidad = nuevaCantidad;
            }
            return Task.CompletedTask;
        }

        public Task VaciarCarritoAsync(Guid clienteId)
        {
            ObtenerOCrear(clienteId).Items.Clear();
            return Task.CompletedTask;
        }

        public Task<(decimal Subtotal, decimal DescuentoElectronica,
                     decimal DescuentoCompraGrande, decimal Total)> CalcularTotalesAsync(Guid clienteId)
        {
            var carrito = ObtenerOCrear(clienteId);
            decimal subtotal = carrito.Items.Sum(i => i.Subtotal);

            // 5 % si algún item es electrónica (aproximado por nombre — en mock no tenemos la categoría)
            decimal descElect  = 0m;
            decimal descGrande = 0m;

            if (subtotal >= 10_000m)
                descGrande = subtotal * 0.10m;

            decimal total = subtotal - descElect - descGrande;
            return Task.FromResult((subtotal, descElect, descGrande, total));
        }

        public Task<int> ObtenerCantidadItemsAsync(Guid clienteId) =>
            Task.FromResult(ObtenerOCrear(clienteId).Items.Sum(i => i.Cantidad));
    }
}
