using System;
using System.Collections.Generic;
using System.Text;

namespace SolarApp.Models
{
    public class Pago : BaseEntity
    {
        public Guid OrdenId { get; set; }

        public decimal Monto { get; set; }

        public DateTime FechaPago { get; set; }

        public MetodoPago MetodoPago { get; set; }

        public EstadoPago Estado { get; set; }
    }

    public class MetodoPagoGuardado : BaseEntity
    {
        public Guid ClienteId { get; set; }

        public string Alias { get; set; } = string.Empty;

        public string Ultimos4Digitos { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;

        public bool Predeterminado { get; set; }
    }

    public class Tarjeta : BaseEntity
    {

        public string Titular { get; set; } = string.Empty;

        public string Ultimos4Digitos { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;
    }

    public enum MetodoPago
    {
        TarjetaCredito,
        TarjetaDebito,
        CreditoTienda
    }

    public enum EstadoPago
    {
        Pendiente,
        Aprobado,
        Rechazado
    }
}
