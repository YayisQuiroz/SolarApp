using SolarApp.Models;

namespace SolarApp.Services
{
    public interface IAuthService
    {
        /// <summary>Registra un nuevo cliente. Devuelve el cliente creado.</summary>
        Task<Cliente> RegistrarAsync(string nombre, string apellido,
                                     string correo, string password);

        /// <summary>Inicia sesión. Devuelve el cliente autenticado o null si falla.</summary>
        Task<Cliente?> IniciarSesionAsync(string correo, string password);

        /// <summary>Envía un correo de recuperación de contraseña.</summary>
        Task EnviarRecuperacionAsync(string correo);

        /// <summary>Cierra la sesión del cliente actual.</summary>
        Task CerrarSesionAsync();

        /// <summary>Devuelve el cliente actualmente autenticado, o null si es invitado.</summary>
        Cliente? ObtenerClienteActual();

        /// <summary>Indica si hay un usuario autenticado (no invitado).</summary>
        bool EstaAutenticado { get; }
    }
}
