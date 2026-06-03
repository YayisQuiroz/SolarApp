using SolarApp.Models;

namespace SolarApp.Services
{
    /// <summary>
    /// Implementación mock de ICatalogoService.
    /// Retorna productos y categorías de paneles solares cargados en memoria.
    /// </summary>
    public class MockCatalogoService : ICatalogoService
    {
        // ── Categorías ────────────────────────────────────────────────────────────
        private static readonly List<Categoria> _categorias =
        [
            new() { Id = Guid.Parse("aaaa0001-0000-0000-0000-000000000001"), Nombre = "Paneles Solares",    Descripcion = "Módulos fotovoltaicos",              FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.Parse("aaaa0002-0000-0000-0000-000000000002"), Nombre = "Inversores",         Descripcion = "Conversión DC/AC",                   FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.Parse("aaaa0003-0000-0000-0000-000000000003"), Nombre = "Baterías",           Descripcion = "Almacenamiento de energía",          FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.Parse("aaaa0004-0000-0000-0000-000000000004"), Nombre = "Accesorios",         Descripcion = "Cables, soportes y conectores",      FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.Parse("aaaa0005-0000-0000-0000-000000000005"), Nombre = "Electrónica",        Descripcion = "Controladores y monitoreo",          FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
        ];

        // ── Productos ─────────────────────────────────────────────────────────────
        private static readonly List<Producto> _productos =
        [
            // Paneles Solares
            new() { Id = Guid.NewGuid(), Nombre = "Panel Solar 550W Monocristalino",    Marca = "JA Solar",    Precio = 4_200m,  PrecioOriginal = 4_800m,  Existencia = 30, TieneMSI = true,  MesesSinIntereses = 12, PorcentajeDescuento = 12, EsElectronica = false, Categoria = _categorias[0], Descripcion = "Panel monocristalino de alta eficiencia 21.5%. Ideal para instalaciones residenciales y comerciales. Garantía de 25 años en potencia.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Panel Solar 400W Policristalino",    Marca = "Canadian Solar", Precio = 2_900m, PrecioOriginal = null,   Existencia = 45, TieneMSI = true,  MesesSinIntereses = 6,  PorcentajeDescuento = 0,  EsElectronica = false, Categoria = _categorias[0], Descripcion = "Panel policristalino robusto y económico. Eficiencia 19.8%. Resistente a condiciones climáticas extremas.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Panel Bifacial 600W",               Marca = "Longi Solar",  Precio = 5_800m,  PrecioOriginal = 6_500m,  Existencia = 12, TieneMSI = true,  MesesSinIntereses = 18, PorcentajeDescuento = 10, EsElectronica = false, Categoria = _categorias[0], Descripcion = "Tecnología bifacial que genera energía por ambas caras. Hasta 30% más producción. Perfecta para techos con buena reflectividad.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Panel Solar 200W Portátil",         Marca = "Renogy",       Precio = 1_850m,  PrecioOriginal = null,    Existencia = 8,  TieneMSI = false, MesesSinIntereses = 0,  PorcentajeDescuento = 0,  EsElectronica = false, Categoria = _categorias[0], Descripcion = "Panel plegable y ligero para uso en campo, campismo o carga de baterías portátiles.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },

            // Inversores
            new() { Id = Guid.NewGuid(), Nombre = "Inversor Híbrido 5kW",              Marca = "Growatt",      Precio = 18_500m, PrecioOriginal = 21_000m, Existencia = 7,  TieneMSI = true,  MesesSinIntereses = 24, PorcentajeDescuento = 11, EsElectronica = true,  Categoria = _categorias[1], Descripcion = "Inversor híbrido con gestión inteligente de batería y red. Compatible con paneles de hasta 8,000Wp. Monitoreo WiFi incluido.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Microinversor 300W",                Marca = "Enphase",      Precio = 3_200m,  PrecioOriginal = null,    Existencia = 25, TieneMSI = true,  MesesSinIntereses = 12, PorcentajeDescuento = 0,  EsElectronica = true,  Categoria = _categorias[1], Descripcion = "Microinversor de instalación por panel. Elimina el punto único de falla. App de monitoreo incluida.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Inversor String 10kW",              Marca = "SMA",          Precio = 32_000m, PrecioOriginal = 36_000m, Existencia = 4,  TieneMSI = true,  MesesSinIntereses = 24, PorcentajeDescuento = 11, EsElectronica = true,  Categoria = _categorias[1], Descripcion = "Inversor de cadena trifásico para instalaciones industriales. Alta eficiencia 98.4%.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },

            // Baterías
            new() { Id = Guid.NewGuid(), Nombre = "Batería LiFePO4 100Ah 48V",        Marca = "EG4",          Precio = 22_000m, PrecioOriginal = 25_000m, Existencia = 5,  TieneMSI = true,  MesesSinIntereses = 24, PorcentajeDescuento = 12, EsElectronica = false, Categoria = _categorias[2], Descripcion = "Batería de litio fosfato de hierro. 6,000 ciclos de vida. Gestión BMS integrada. Apilable hasta 15 unidades.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Banco Baterías AGM 200Ah 12V",     Marca = "Trojan",       Precio = 8_400m,  PrecioOriginal = null,    Existencia = 10, TieneMSI = true,  MesesSinIntereses = 12, PorcentajeDescuento = 0,  EsElectronica = false, Categoria = _categorias[2], Descripcion = "Batería AGM de ciclo profundo para sistemas off-grid. Libre de mantenimiento. Excelente desempeño en climas cálidos.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Powerwall Compatible 10kWh",       Marca = "BYD",          Precio = 45_000m, PrecioOriginal = 50_000m, Existencia = 3,  TieneMSI = true,  MesesSinIntereses = 24, PorcentajeDescuento = 10, EsElectronica = false, Categoria = _categorias[2], Descripcion = "Sistema de almacenamiento doméstico tipo all-in-one. Compatible con la mayoría de inversores del mercado.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },

            // Accesorios
            new() { Id = Guid.NewGuid(), Nombre = "Kit Montaje Techo 4 Paneles",      Marca = "IronRidge",    Precio = 1_200m,  PrecioOriginal = null,    Existencia = 40, TieneMSI = false, MesesSinIntereses = 0,  PorcentajeDescuento = 0,  EsElectronica = false, Categoria = _categorias[3], Descripcion = "Estructura de aluminio anodizado para montaje de 4 paneles en techo inclinado. Incluye rieles, abrazaderas y tornillería inoxidable.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Cable Solar 6mm² (50m)",           Marca = "Prysmian",     Precio = 680m,    PrecioOriginal = null,    Existencia = 60, TieneMSI = false, MesesSinIntereses = 0,  PorcentajeDescuento = 0,  EsElectronica = false, Categoria = _categorias[3], Descripcion = "Cable fotovoltaico doble aislamiento, resistente a UV y temperatura. Certificado TÜV. Bobina de 50 metros.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Conector MC4 (Caja 10 pares)",     Marca = "Staubli",      Precio = 320m,    PrecioOriginal = 380m,    Existencia = 100,TieneMSI = false, MesesSinIntereses = 0,  PorcentajeDescuento = 15, EsElectronica = false, Categoria = _categorias[3], Descripcion = "Conectores MC4 originales IP67. Resistentes a humedad, polvo y temperatura extrema. Incluye herramienta de montaje.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },

            // Electrónica
            new() { Id = Guid.NewGuid(), Nombre = "Controlador MPPT 60A 48V",         Marca = "Victron",      Precio = 7_500m,  PrecioOriginal = 8_800m,  Existencia = 15, TieneMSI = true,  MesesSinIntereses = 12, PorcentajeDescuento = 14, EsElectronica = true,  Categoria = _categorias[4], Descripcion = "Controlador de carga MPPT con algoritmo de seguimiento ultra-rápido. Bluetooth integrado. App VictronConnect.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Monitor de Energía WiFi",           Marca = "Shelly",       Precio = 950m,    PrecioOriginal = null,    Existencia = 35, TieneMSI = false, MesesSinIntereses = 0,  PorcentajeDescuento = 0,  EsElectronica = true,  Categoria = _categorias[4], Descripcion = "Medidor de energía inteligente con conexión WiFi. Mide consumo en tiempo real. Compatible con Home Assistant y Alexa.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Analizador de Batería BT",         Marca = "Victron",      Precio = 1_400m,  PrecioOriginal = 1_600m,  Existencia = 20, TieneMSI = false, MesesSinIntereses = 0,  PorcentajeDescuento = 12, EsElectronica = true,  Categoria = _categorias[4], Descripcion = "Monitor de baterías Bluetooth. Mide voltaje, corriente, estado de carga y temperatura. Historial en app.", FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
        ];

        // ── Ofertas MSI ───────────────────────────────────────────────────────────
        private static readonly List<OfertaMSI> _ofertasMSI =
        [
            new() { Id = Guid.NewGuid(), MesesSinIntereses = 6,  MontoMinimo = 3_000m,  Activa = true },
            new() { Id = Guid.NewGuid(), MesesSinIntereses = 12, MontoMinimo = 8_000m,  Activa = true },
            new() { Id = Guid.NewGuid(), MesesSinIntereses = 18, MontoMinimo = 15_000m, Activa = true },
            new() { Id = Guid.NewGuid(), MesesSinIntereses = 24, MontoMinimo = 25_000m, Activa = true },
        ];

        // ── Descuentos ────────────────────────────────────────────────────────────
        private static readonly List<Descuento> _descuentos =
        [
            new() { Id = Guid.NewGuid(), Nombre = "Temporada Solar",    Porcentaje = 10, Permanente = false, FechaInicio = DateTime.Now, FechaFin = DateTime.Now.AddDays(30), FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Compra Grande",      Porcentaje = 10, Permanente = true,  FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
            new() { Id = Guid.NewGuid(), Nombre = "Descuento Electrónica", Porcentaje = 5, Permanente = true, FechaCreacion = DateTime.Now, FechaActualizacion = DateTime.Now },
        ];

        // ── Implementación ────────────────────────────────────────────────────────

        public Task<List<Producto>> ObtenerProductosAsync() =>
            Task.FromResult(_productos);

        public Task<List<Producto>> ObtenerPorCategoriaAsync(Guid categoriaId) =>
            Task.FromResult(_productos.Where(p => p.Categoria.Id == categoriaId).ToList());

        public Task<List<Producto>> BuscarAsync(string texto)
        {
            var q = texto.ToLower();
            return Task.FromResult(_productos
                .Where(p => p.Nombre.ToLower().Contains(q) || p.Marca.ToLower().Contains(q))
                .ToList());
        }

        public Task<Producto?> ObtenerProductoAsync(Guid productoId) =>
            Task.FromResult(_productos.FirstOrDefault(p => p.Id == productoId));

        public Task<List<Categoria>> ObtenerCategoriasAsync() =>
            Task.FromResult(_categorias);

        public Task<List<Producto>> ObtenerDestacadosAsync() =>
            Task.FromResult(_productos.Where(p => p.PorcentajeDescuento > 0).Take(4).ToList());

        public Task<List<OfertaMSI>> ObtenerOfertasMSIAsync() =>
            Task.FromResult(_ofertasMSI.Where(o => o.Activa).ToList());

        public Task<List<Descuento>> ObtenerDescuentosAsync() =>
            Task.FromResult(_descuentos);
    }
}
