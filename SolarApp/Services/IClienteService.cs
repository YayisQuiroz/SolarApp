using SolarApp.Models;

namespace SolarApp.Services
{
    public interface IClienteService
    {
        /// <summary>Devuelve el perfil completo del cliente.</summary>
        Task<Cliente?> ObtenerPerfilAsync(Guid clienteId);

        /// <summary>Actualiza los datos del perfil del cliente.</summary>
        Task<Cliente> ActualizarPerfilAsync(Cliente cliente);

        /// <summary>Devuelve las direcciones guardadas del cliente.</summary>
        Task<List<Direccion>> ObtenerDireccionesAsync(Guid clienteId);

        /// <summary>Agrega una nueva dirección al cliente.</summary>
        Task<Direccion> AgregarDireccionAsync(Guid clienteId, Direccion direccion);

        /// <summary>Elimina una dirección guardada.</summary>
        Task EliminarDireccionAsync(Guid clienteId, Guid direccionId);

        /// <summary>Devuelve los productos favoritos del cliente.</summary>
        Task<List<Favorito>> ObtenerFavoritosAsync(Guid clienteId);

        /// <summary>Agrega un producto a favoritos.</summary>
        Task AgregarFavoritoAsync(Guid clienteId, Guid productoId);

        /// <summary>Elimina un producto de favoritos.</summary>
        Task EliminarFavoritoAsync(Guid clienteId, Guid productoId);

        /// <summary>Devuelve las notificaciones del cliente.</summary>
        Task<List<Notificacion>> ObtenerNotificacionesAsync(Guid clienteId);

        /// <summary>Marca una notificación como leída.</summary>
        Task MarcarNotificacionLeidaAsync(Guid notificacionId);
    }
}
