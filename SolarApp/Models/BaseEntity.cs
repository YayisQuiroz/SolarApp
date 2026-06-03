using System;
using System.Collections.Generic;
using System.Text;

namespace SolarApp.Models;

public abstract class BaseEntity
{
    public Guid Id { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaActualizacion { get; set; }
}