using System;
using System.Collections.Generic;
using System.Text;

namespace SolarApp.Models
{
    public class Envio : BaseEntity
    {
        public string NumeroGuia { get; set; } = string.Empty;

        public EstadoEnvio EstadoActual { get; set; }

        public DateTime FechaEstimadaEntrega { get; set; }

        public List<EventoSeguimiento> Eventos { get; set; } = [];
    }
    public class EventoSeguimiento
    {
        public DateTime Fecha { get; set; }

        public EstadoEnvio Estado { get; set; }

        public string Comentario { get; set; } = string.Empty;
    }

    public enum EstadoEnvio
    {
        Preparando,
        EnTransito,
        IntentoEntrega,
        Reprogramado,
        Entregado
    }
}
