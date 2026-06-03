using SolarApp.Models;

namespace SolarApp.Services
{
    public interface IOrdenService
    {
        /// <summary>
        /// Crea una nueva orden a partir del carrito activo del cliente.
        /// Aplica los descuentos correspondientes y devuelve la orden creada.
        /// </summary>
        Task<Orden> CrearOrdenAsync(Guid clienteId, Guid direccionId,
                                    MetodoPago metodoPago, int? mesesSinIntereses = null);

        /// <summary>Devuelve el historial de pedidos del cliente.</summary>
        Task<List<Pedido>> ObtenerPedidosAsync(Guid clienteId);

        /// <summary>Devuelve el detalle de un pedido específico.</summary>
        Task<Pedido?> ObtenerPedidoAsync(Guid pedidoId);

        /// <summary>Devuelve las órdenes activas (no entregadas ni canceladas).</summary>
        Task<List<Pedido>> ObtenerPedidosActivosAsync(Guid clienteId);

        /// <summary>Cancela un pedido si su estado lo permite.</summary>
        Task<bool> CancelarPedidoAsync(Guid pedidoId);
    }
}
