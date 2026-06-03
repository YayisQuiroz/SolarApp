using System;
using System.Collections.Generic;
using System.Text;

namespace SolarApp.Models
{
    public class Carrito : BaseEntity
    {
        public Guid ClienteId { get; set; }

        public List<ItemCarrito> Items { get; set; } = [];
    }

    public class ItemCarrito
    {
        public Guid ProductoId { get; set; }

        public string NombreProducto { get; set; } = string.Empty;

        public decimal PrecioUnitario { get; set; }

        public int Cantidad { get; set; }

        public decimal Subtotal => PrecioUnitario * Cantidad;
    }
}
