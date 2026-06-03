using SolarApp.Models;

namespace SolarApp.Services
{
    public interface IPagoService
    {
        /// <summary>
        /// Procesa el pago de una orden.
        /// Devuelve el Pago resultante con su estado (Aprobado / Rechazado).
        /// </summary>
        Task<Pago> ProcesarPagoAsync(Guid ordenId, decimal monto,
                                      MetodoPago metodoPago,
                                      Tarjeta? tarjeta = null,
                                      int? mesesSinIntereses = null);

        /// <summary>Devuelve los métodos de pago guardados del cliente.</summary>
        Task<List<MetodoPagoGuardado>> ObtenerMetodosPagoAsync(Guid clienteId);

        /// <summary>Guarda un nuevo método de pago para el cliente.</summary>
        Task<MetodoPagoGuardado> GuardarMetodoPagoAsync(Guid clienteId,
                                                          MetodoPagoGuardado metodo);

        /// <summary>Elimina un método de pago guardado.</summary>
        Task EliminarMetodoPagoAsync(Guid clienteId, Guid metodoPagoId);

        /// <summary>Calcula el pago mensual para un monto con MSI.</summary>
        decimal CalcularPagoMensualMSI(decimal monto, int meses, double tasaAnual);
    }
}
