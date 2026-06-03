using System;
using System.Collections.Generic;
using System.Text;

namespace SolarApp.Models
{
    public class Cliente : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }

        public bool TieneCredito { get; set; }

        public Direccion DireccionPrincipal { get; set; } = new();
    }

    public class Invitado 
    {
        public string SessionId { get; set; } = string.Empty;
    }

    public class Direccion : BaseEntity
    {
        public string Calle { get; set; } = string.Empty;

        public string Numero { get; set; } = string.Empty;

        public string Colonia { get; set; } = string.Empty;

        public string Ciudad { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public string CodigoPostal { get; set; } = string.Empty;
        public List<Direccion> Direcciones { get; set; } = [];
    }

    public class Favorito : BaseEntity
    {
        public Guid ClienteId { get; set; }

        public Guid ProductoId { get; set; }

        public DateTime FechaAgregado { get; set; }
    }

    public class Notificacion : BaseEntity
    {

        public Guid ClienteId { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Mensaje { get; set; } = string.Empty;

        public bool Leida { get; set; }

        public DateTime Fecha { get; set; }
    }

}
