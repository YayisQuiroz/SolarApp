using System;
using System.Collections.Generic;
using System.Text;

namespace SolarApp.Models
{

    public class Categoria : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }

    public class Producto : BaseEntity
    {

        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public decimal? PrecioOriginal { get; set; }

        public int Existencia { get; set; }

        public bool TieneMSI { get; set; }

        public int MesesSinIntereses { get; set; }

        public decimal PorcentajeDescuento { get; set; }

        public bool EsElectronica { get; set; }

        public string ImagenUrl { get; set; } = string.Empty;

        public Categoria Categoria { get; set; } = new();
    }

    public class OfertaMSI
    {
        public Guid Id { get; set; }

        public int MesesSinIntereses { get; set; }

        public decimal MontoMinimo { get; set; }

        public bool Activa { get; set; }
    }

    public class Descuento : BaseEntity
    {

        public string Nombre { get; set; } = string.Empty;

        public decimal Porcentaje { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public bool Permanente { get; set; }
    }


}

