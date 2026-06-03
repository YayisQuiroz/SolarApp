using SolarApp.Models;

namespace SolarApp.Services
{
    public interface ICreditoService
    {
        /// <summary>Devuelve el crédito activo del cliente.</summary>
        Task<CreditoCliente?> ObtenerCreditoAsync(Guid clienteId);

        /// <summary>
        /// Devuelve la tasa de interés anual aplicable:
        /// - 10% si BuenHistorial == true
        /// - 12% si BuenHistorial == false
        /// </summary>
        Task<decimal> ObtenerTasaInteresAsync(Guid clienteId);

        /// <summary>Devuelve el historial de movimientos de crédito.</summary>
        Task<List<HistorialCredito>> ObtenerHistorialAsync(Guid clienteId);

        /// <summary>Devuelve los pagos registrados al crédito.</summary>
        Task<List<PagoCredito>> ObtenerPagosAsync(Guid clienteId);

        /// <summary>Verifica si el cliente tiene saldo suficiente para una compra.</summary>
        Task<bool> TieneSaldoDisponibleAsync(Guid clienteId, decimal monto);

        /// <summary>Aplica un cargo al crédito del cliente.</summary>
        Task<bool> AplicarCargoAsync(Guid clienteId, decimal monto, string concepto);
    }
}
