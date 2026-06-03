using System;
using System.Collections.Generic;
using System.Text;

namespace SolarApp.Models
{
    public class CreditoCliente : BaseEntity
    {
        public Guid ClienteId { get; set; }

        public decimal LimiteCredito { get; set; }

        public decimal SaldoActual { get; set; }

        public decimal TasaInteresAnual { get; set; }

        public DateTime FechaOtorgamiento { get; set; }

        public bool BuenHistorial { get; set; }
    }

    public class CargoRecurrente : BaseEntity
    {
        public Guid CreditoId { get; set; }

        public decimal Monto { get; set; }

        public DateTime FechaCargo { get; set; }

        public bool Pagado { get; set; }
    }

    public class HistorialCredito : BaseEntity
    {
        public DateTime FechaMovimiento { get; set; }

        public string Concepto { get; set; } = string.Empty;

        public decimal Monto { get; set; }
    }

    public class PagoCredito : BaseEntity
    {
        public DateTime FechaPago { get; set; }

        public decimal Monto { get; set; }

        public bool Puntual { get; set; }
    }

    public enum EstadoCredito
    {
        Activo,
        Suspendido,
        Liquidado
    }
}
