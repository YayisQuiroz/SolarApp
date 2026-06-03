using SolarApp.Models;

namespace SolarApp.Services
{
    // ═══════════════════════════════════════════════════════════════════════════
    //  MockClienteService
    // ═══════════════════════════════════════════════════════════════════════════
    /// <summary>
    /// Perfil, direcciones, favoritos y notificaciones en memoria.
    /// </summary>
    public class MockClienteService : IClienteService
    {
        private static readonly List<Favorito> _favoritos = [];
        private static readonly List<Notificacion> _notificaciones =
        [
            new()
            {
                Id         = Guid.NewGuid(),
                ClienteId  = Guid.Parse("11111111-0000-0000-0000-000000000001"),
                Titulo     = "¡Bienvenido a SolarApp!",
                Mensaje    = "Gracias por registrarte. Descubre nuestros productos y aprovecha los meses sin intereses.",
                Leida      = false,
                Fecha      = DateTime.Now.AddHours(-2),
                FechaCreacion = DateTime.Now.AddHours(-2),
                FechaActualizacion = DateTime.Now.AddHours(-2)
            },
            new()
            {
                Id         = Guid.NewGuid(),
                ClienteId  = Guid.Parse("11111111-0000-0000-0000-000000000001"),
                Titulo     = "Oferta especial paneles 550W",
                Mensaje    = "Por tiempo limitado: 12% de descuento en paneles monocristalinos JA Solar.",
                Leida      = false,
                Fecha      = DateTime.Now.AddDays(-1),
                FechaCreacion = DateTime.Now.AddDays(-1),
                FechaActualizacion = DateTime.Now.AddDays(-1)
            }
        ];

        // Almacén de clientes compartido con MockAuthService (simulado con referencia estática)
        private static readonly List<Cliente> _clientes = [];

        public Task<Cliente?> ObtenerPerfilAsync(Guid clienteId)
        {
            // Intentamos encontrarlo; si no está, devolvemos un cliente demo
            var c = _clientes.FirstOrDefault(x => x.Id == clienteId);
            if (c is null && clienteId == Guid.Parse("11111111-0000-0000-0000-000000000001"))
            {
                c = new Cliente
                {
                    Id = clienteId,
                    Nombre = "Carlos", Apellido = "Ramírez",
                    Correo = "carlos@solar.mx", Telefono = "844 123 4567",
                    TieneCredito = true, FechaRegistro = DateTime.Now.AddMonths(-6),
                    FechaCreacion = DateTime.Now.AddMonths(-6), FechaActualizacion = DateTime.Now,
                    DireccionPrincipal = new Direccion
                    {
                        Id = Guid.NewGuid(), Calle = "Av. Prolongación Cuauhtémoc", Numero = "3462",
                        Colonia = "Los Pinos", Ciudad = "Monclova", Estado = "Coahuila",
                        CodigoPostal = "25750", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now
                    }
                };
            }
            return Task.FromResult(c);
        }

        public Task<Cliente> ActualizarPerfilAsync(Cliente cliente)
        {
            cliente.FechaActualizacion = DateTime.Now;
            return Task.FromResult(cliente);
        }

        public Task<List<Direccion>> ObtenerDireccionesAsync(Guid clienteId)
        {
            var dirs = new List<Direccion>
            {
                new() { Id = Guid.NewGuid(), Calle = "Av. Prolongación Cuauhtémoc", Numero = "3462",
                        Colonia = "Los Pinos", Ciudad = "Monclova", Estado = "Coahuila",
                        CodigoPostal = "25750", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now }
            };
            return Task.FromResult(dirs);
        }

        public Task<Direccion> AgregarDireccionAsync(Guid clienteId, Direccion direccion)
        {
            direccion.Id = Guid.NewGuid();
            direccion.FechaCreacion = DateTime.Now;
            direccion.FechaActualizacion = DateTime.Now;
            return Task.FromResult(direccion);
        }

        public Task EliminarDireccionAsync(Guid clienteId, Guid direccionId) =>
            Task.CompletedTask;

        public Task<List<Favorito>> ObtenerFavoritosAsync(Guid clienteId) =>
            Task.FromResult(_favoritos.Where(f => f.ClienteId == clienteId).ToList());

        public Task AgregarFavoritoAsync(Guid clienteId, Guid productoId)
        {
            if (!_favoritos.Any(f => f.ClienteId == clienteId && f.ProductoId == productoId))
                _favoritos.Add(new Favorito { Id = Guid.NewGuid(), ClienteId = clienteId, ProductoId = productoId, FechaAgregado = DateTime.Now, FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now });
            return Task.CompletedTask;
        }

        public Task EliminarFavoritoAsync(Guid clienteId, Guid productoId)
        {
            _favoritos.RemoveAll(f => f.ClienteId == clienteId && f.ProductoId == productoId);
            return Task.CompletedTask;
        }

        public Task<List<Notificacion>> ObtenerNotificacionesAsync(Guid clienteId) =>
            Task.FromResult(_notificaciones.Where(n => n.ClienteId == clienteId).ToList());

        public Task MarcarNotificacionLeidaAsync(Guid notificacionId)
        {
            var n = _notificaciones.FirstOrDefault(x => x.Id == notificacionId);
            if (n is not null) n.Leida = true;
            return Task.CompletedTask;
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  MockCreditoService
    // ═══════════════════════════════════════════════════════════════════════════
    /// <summary>
    /// Crédito, historial y pagos simulados en memoria.
    /// El cliente demo tiene $50,000 MXN de crédito disponible.
    /// </summary>
    public class MockCreditoService : ICreditoService
    {
        private static readonly List<CreditoCliente> _creditos =
        [
            new()
            {
                Id = Guid.NewGuid(),
                ClienteId = Guid.Parse("11111111-0000-0000-0000-000000000001"),
                LimiteCredito = 50_000m, SaldoActual = 50_000m,
                TasaInteresAnual = 0.10m, BuenHistorial = true,
                FechaOtorgamiento = DateTime.Now.AddMonths(-6),
                FechaCreacion = DateTime.Now.AddMonths(-6), FechaActualizacion = DateTime.Now
            }
        ];

        private static readonly List<HistorialCredito> _historial =
        [
            new() { Id = Guid.NewGuid(), FechaMovimiento = DateTime.Now.AddMonths(-3), Concepto = "Compra Panel 550W", Monto = 4_200m, FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), FechaMovimiento = DateTime.Now.AddMonths(-2), Concepto = "Pago parcial",      Monto = -2_000m, FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
        ];

        private static readonly List<PagoCredito> _pagos =
        [
            new() { Id = Guid.NewGuid(), FechaPago = DateTime.Now.AddMonths(-2), Monto = 2_000m, Puntual = true, FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now }
        ];

        public Task<CreditoCliente?> ObtenerCreditoAsync(Guid clienteId) =>
            Task.FromResult(_creditos.FirstOrDefault(c => c.ClienteId == clienteId));

        public Task<decimal> ObtenerTasaInteresAsync(Guid clienteId)
        {
            var c = _creditos.FirstOrDefault(x => x.ClienteId == clienteId);
            return Task.FromResult(c?.BuenHistorial == true ? 0.10m : 0.12m);
        }

        public Task<List<HistorialCredito>> ObtenerHistorialAsync(Guid clienteId) =>
            Task.FromResult(_historial);

        public Task<List<PagoCredito>> ObtenerPagosAsync(Guid clienteId) =>
            Task.FromResult(_pagos);

        public Task<bool> TieneSaldoDisponibleAsync(Guid clienteId, decimal monto)
        {
            var c = _creditos.FirstOrDefault(x => x.ClienteId == clienteId);
            return Task.FromResult(c is not null && c.SaldoActual >= monto);
        }

        public Task<bool> AplicarCargoAsync(Guid clienteId, decimal monto, string concepto)
        {
            var c = _creditos.FirstOrDefault(x => x.ClienteId == clienteId);
            if (c is null || c.SaldoActual < monto) return Task.FromResult(false);
            c.SaldoActual -= monto;
            _historial.Add(new HistorialCredito { Id = Guid.NewGuid(), FechaMovimiento = DateTime.Now, Concepto = concepto, Monto = monto, FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now });
            return Task.FromResult(true);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  MockEnvioService
    // ═══════════════════════════════════════════════════════════════════════════
    /// <summary>
    /// Devuelve un envío de prueba con timeline de seguimiento completo.
    /// </summary>
    public class MockEnvioService : IEnvioService
    {
        private static readonly List<EventoSeguimiento> _eventos =
        [
            new() { Fecha = DateTime.Now.AddDays(-5), Estado = EstadoEnvio.Preparando,      Comentario = "Pedido recibido y en preparación en nuestro almacén." },
            new() { Fecha = DateTime.Now.AddDays(-3), Estado = EstadoEnvio.EnTransito,      Comentario = "Paquete enviado desde Monterrey, N.L. — Guía: SLR2024001" },
            new() { Fecha = DateTime.Now.AddDays(-1), Estado = EstadoEnvio.IntentoEntrega,  Comentario = "Se intentó la entrega. No había nadie en el domicilio." },
            new() { Fecha = DateTime.Now,             Estado = EstadoEnvio.Entregado,        Comentario = "¡Paquete entregado exitosamente!" },
        ];

        private static readonly Envio _envioDemo = new()
        {
            Id                   = Guid.NewGuid(),
            NumeroGuia           = "SLR2024001",
            EstadoActual         = EstadoEnvio.Entregado,
            FechaEstimadaEntrega = DateTime.Now,
            Eventos              = _eventos,
            FechaCreacion        = DateTime.Now.AddDays(-5),
            FechaActualizacion   = DateTime.Now
        };

        public Task<Envio?> ObtenerEnvioAsync(Guid pedidoId) =>
            Task.FromResult<Envio?>(_envioDemo);

        public Task<List<EventoSeguimiento>> ObtenerEventosAsync(Guid envioId) =>
            Task.FromResult(_eventos);

        public Task<EstadoEnvio> ObtenerEstadoActualAsync(Guid envioId) =>
            Task.FromResult(_envioDemo.EstadoActual);
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  MockOrdenService
    // ═══════════════════════════════════════════════════════════════════════════
    /// <summary>
    /// Crea órdenes en memoria y mantiene historial de pedidos por cliente.
    /// Usa MockCarritoService internamente para construir el detalle.
    /// </summary>
    public class MockOrdenService : IOrdenService
    {
        private static readonly List<Pedido> _pedidos =
        [
            new()
            {
                Id            = Guid.Parse("bbbb0001-0000-0000-0000-000000000001"),
                NumeroPedido  = "SOL-0001",
                FechaCompra   = DateTime.Now.AddMonths(-2),
                Estado        = EstadoOrden.Entregada,
                Total         = 4_200m,
                FechaCreacion = DateTime.Now.AddMonths(-2),
                FechaActualizacion = DateTime.Now,
                Productos     =
                [
                    new() { ProductoId = Guid.Empty, NombreProducto = "Panel Solar 550W Monocristalino", Cantidad = 1, PrecioUnitario = 4_200m, Importe = 4_200m }
                ]
            },
            new()
            {
                Id            = Guid.Parse("bbbb0002-0000-0000-0000-000000000002"),
                NumeroPedido  = "SOL-0002",
                FechaCompra   = DateTime.Now.AddDays(-5),
                Estado        = EstadoOrden.Enviada,
                Total         = 22_000m,
                FechaCreacion = DateTime.Now.AddDays(-5),
                FechaActualizacion = DateTime.Now,
                Productos     =
                [
                    new() { ProductoId = Guid.Empty, NombreProducto = "Batería LiFePO4 100Ah 48V", Cantidad = 1, PrecioUnitario = 22_000m, Importe = 22_000m }
                ]
            }
        ];

        private static readonly ICarritoService _carritoService = new MockCarritoService();

        public async Task<Orden> CrearOrdenAsync(Guid clienteId, Guid direccionId,
                                                  MetodoPago metodoPago, int? mesesSinIntereses = null)
        {
            var carrito = await _carritoService.ObtenerCarritoAsync(clienteId);
            var (subtotal, descElect, descGrande, total) = await _carritoService.CalcularTotalesAsync(clienteId);

            var orden = new Orden
            {
                Id                 = Guid.NewGuid(),
                ClienteId          = clienteId,
                Fecha              = DateTime.Now,
                Subtotal           = subtotal,
                DescuentoAplicado  = descElect + descGrande,
                Total              = total,
                Estado             = EstadoOrden.Pagada,
                FechaCreacion      = DateTime.Now,
                FechaActualizacion = DateTime.Now,
                Productos          = carrito.Items.Select(i => new DetalleOrden
                {
                    ProductoId     = i.ProductoId,
                    NombreProducto = i.NombreProducto,
                    Cantidad       = i.Cantidad,
                    PrecioUnitario = i.PrecioUnitario,
                    Importe        = i.Subtotal
                }).ToList()
            };

            var pedido = new Pedido
            {
                Id            = orden.Id,
                NumeroPedido  = $"SOL-{_pedidos.Count + 1:0000}",
                FechaCompra   = orden.Fecha,
                Estado        = EstadoOrden.Procesando,
                Total         = orden.Total,
                Productos     = orden.Productos,
                FechaCreacion = DateTime.Now,
                FechaActualizacion = DateTime.Now
            };
            _pedidos.Add(pedido);

            await _carritoService.VaciarCarritoAsync(clienteId);
            return orden;
        }

        public Task<List<Pedido>> ObtenerPedidosAsync(Guid clienteId) =>
            Task.FromResult(_pedidos);

        public Task<Pedido?> ObtenerPedidoAsync(Guid pedidoId) =>
            Task.FromResult(_pedidos.FirstOrDefault(p => p.Id == pedidoId));

        public Task<List<Pedido>> ObtenerPedidosActivosAsync(Guid clienteId) =>
            Task.FromResult(_pedidos
                .Where(p => p.Estado != EstadoOrden.Entregada && p.Estado != EstadoOrden.Cancelada)
                .ToList());

        public Task<bool> CancelarPedidoAsync(Guid pedidoId)
        {
            var pedido = _pedidos.FirstOrDefault(p => p.Id == pedidoId);
            if (pedido is null || pedido.Estado == EstadoOrden.Entregada) return Task.FromResult(false);
            pedido.Estado = EstadoOrden.Cancelada;
            return Task.FromResult(true);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  MockPagoService
    // ═══════════════════════════════════════════════════════════════════════════
    /// <summary>
    /// Simula el procesamiento de pagos. Siempre aprueba (mock).
    /// Incluye un método de pago guardado demo.
    /// </summary>
    public class MockPagoService : IPagoService
    {
        private static readonly List<MetodoPagoGuardado> _metodos =
        [
            new()
            {
                Id               = Guid.NewGuid(),
                ClienteId        = Guid.Parse("11111111-0000-0000-0000-000000000001"),
                Alias            = "Mi Visa",
                Ultimos4Digitos  = "4242",
                Marca            = "Visa",
                Predeterminado   = true,
                FechaCreacion    = DateTime.Now.AddMonths(-3),
                FechaActualizacion = DateTime.Now
            }
        ];

        public Task<Pago> ProcesarPagoAsync(Guid ordenId, decimal monto,
                                              MetodoPago metodoPago,
                                              Tarjeta? tarjeta = null,
                                              int? mesesSinIntereses = null)
        {
            // Mock: simula procesamiento de 1 segundo y siempre aprueba
            var pago = new Pago
            {
                Id         = Guid.NewGuid(),
                OrdenId    = ordenId,
                Monto      = monto,
                FechaPago  = DateTime.Now,
                MetodoPago = metodoPago,
                Estado     = EstadoPago.Aprobado,
                FechaCreacion = DateTime.Now,
                FechaActualizacion = DateTime.Now
            };
            return Task.FromResult(pago);
        }

        public Task<List<MetodoPagoGuardado>> ObtenerMetodosPagoAsync(Guid clienteId) =>
            Task.FromResult(_metodos.Where(m => m.ClienteId == clienteId).ToList());

        public Task<MetodoPagoGuardado> GuardarMetodoPagoAsync(Guid clienteId, MetodoPagoGuardado metodo)
        {
            metodo.Id = Guid.NewGuid();
            metodo.ClienteId = clienteId;
            metodo.FechaCreacion = DateTime.Now;
            metodo.FechaActualizacion = DateTime.Now;
            _metodos.Add(metodo);
            return Task.FromResult(metodo);
        }

        public Task EliminarMetodoPagoAsync(Guid clienteId, Guid metodoPagoId)
        {
            _metodos.RemoveAll(m => m.Id == metodoPagoId && m.ClienteId == clienteId);
            return Task.CompletedTask;
        }

        public decimal CalcularPagoMensualMSI(decimal monto, int meses, double tasaAnual)
        {
            double r = tasaAnual / 12;
            return (decimal)((double)monto * r / (1 - Math.Pow(1 + r, -meses)));
        }
    }
}
