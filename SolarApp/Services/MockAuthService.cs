using SolarApp.Models;

namespace SolarApp.Services
{
    /// <summary>
    /// Implementación mock de IAuthService.
    /// Guarda usuarios en memoria (lista estática) durante la sesión de la app.
    /// No hay backend: login, registro y recuperación son simulados.
    /// </summary>
    public class MockAuthService : IAuthService
    {
        // ── "Base de datos" en memoria ────────────────────────────────────────────
        private static readonly List<Cliente> _clientes =
        [
            new Cliente
            {
                Id               = Guid.Parse("11111111-0000-0000-0000-000000000001"),
                Nombre           = "Carlos",
                Apellido         = "Ramírez",
                Correo           = "carlos@solar.mx",
                PasswordHash     = "Test1234!",   // mock: guardamos el password directo
                Telefono         = "844 123 4567",
                TieneCredito     = true,
                FechaRegistro    = DateTime.Now.AddMonths(-6),
                FechaCreacion    = DateTime.Now.AddMonths(-6),
                FechaActualizacion = DateTime.Now,
                DireccionPrincipal = new Direccion
                {
                    Id           = Guid.NewGuid(),
                    Calle        = "Av. Prolongación Cuauhtémoc",
                    Numero       = "3462",
                    Colonia      = "Los Pinos",
                    Ciudad       = "Monclova",
                    Estado       = "Coahuila",
                    CodigoPostal = "25750",
                    FechaCreacion = DateTime.Now,
                    FechaActualizacion = DateTime.Now
                }
            }
        ];

        private static Cliente? _clienteActual;

        // ── IAuthService ──────────────────────────────────────────────────────────

        public Cliente? ObtenerClienteActual() => _clienteActual;

        public bool EstaAutenticado => _clienteActual is not null;

        public Task<Cliente> RegistrarAsync(string nombre, string apellido,
                                             string correo, string password)
        {
            // Verifica si ya existe
            if (_clientes.Any(c => c.Correo.Equals(correo, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe una cuenta con ese correo.");

            var nuevo = new Cliente
            {
                Id                 = Guid.NewGuid(),
                Nombre             = nombre,
                Apellido           = apellido,
                Correo             = correo,
                PasswordHash       = password,
                FechaRegistro      = DateTime.Now,
                FechaCreacion      = DateTime.Now,
                FechaActualizacion = DateTime.Now,
                TieneCredito       = false,
                DireccionPrincipal = new Direccion
                {
                    Id                 = Guid.NewGuid(),
                    FechaCreacion      = DateTime.Now,
                    FechaActualizacion = DateTime.Now
                }
            };

            _clientes.Add(nuevo);
            _clienteActual = nuevo;
            return Task.FromResult(nuevo);
        }

        public Task<Cliente?> IniciarSesionAsync(string correo, string password)
        {
            var cliente = _clientes.FirstOrDefault(c =>
                c.Correo.Equals(correo, StringComparison.OrdinalIgnoreCase) &&
                c.PasswordHash == password);

            _clienteActual = cliente;
            return Task.FromResult(cliente);
        }

        public Task EnviarRecuperacionAsync(string correo)
        {
            // Mock: simula un delay de red y no hace nada más
            return Task.Delay(800);
        }

        public Task CerrarSesionAsync()
        {
            _clienteActual = null;
            return Task.CompletedTask;
        }
    }
}
