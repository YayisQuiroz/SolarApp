using SolarApp.Models;

namespace SolarApp.Services
{
    public interface IEnvioService
    {
        /// <summary>Devuelve el envío asociado a un pedido.</summary>
        Task<Envio?> ObtenerEnvioAsync(Guid pedidoId);

        /// <summary>Devuelve el historial de eventos de seguimiento de un envío.</summary>
        Task<List<EventoSeguimiento>> ObtenerEventosAsync(Guid envioId);

        /// <summary>Devuelve el estado actual del envío.</summary>
        Task<EstadoEnvio> ObtenerEstadoActualAsync(Guid envioId);
    }
}
