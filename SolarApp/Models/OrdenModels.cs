using System;
using System.Collections.Generic;
using System.Text;

namespace SolarApp.Models
{
    public class Orden : BaseEntity
    {
        public Guid ClienteId { get; set; }

        public DateTime Fecha { get; set; }

        public decimal Subtotal { get; set; }

        public decimal DescuentoAplicado { get; set; }

        public decimal Total { get; set; }

        public EstadoOrden Estado { get; set; }

        public List<DetalleOrden> Productos { get; set; } = [];
    }
    public class Pedido : BaseEntity
    {
        public string NumeroPedido { get; set; } = string.Empty;

        public DateTime FechaCompra { get; set; }

        public EstadoOrden Estado { get; set; }

        public decimal Total { get; set; }

        public List<DetalleOrden> Productos { get; set; } = [];
    }

    public class DetalleOrden
    {
        public Guid ProductoId { get; set; }

        public string NombreProducto { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Importe { get; set; }
    }

    public enum EstadoOrden
    {
        Pendiente,
        Pagada,
        Procesando,
        Enviada,
        Entregada,
        Cancelada
    }
}
