using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Tratamiento
{
    public int Id { get; set; }

    public decimal CostoPuntosFinal { get; set; }

    public DateTime FechaHora { get; set; }

    public string Estado { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int IdCliente { get; set; }

    public int IdDoctor { get; set; }

    public int IdCita { get; set; }

    public int IdTiposServicio { get; set; }

    public virtual Citum IdCitaNavigation { get; set; } = null!;

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Doctor IdDoctorNavigation { get; set; } = null!;

    public virtual Tiposervicio IdTiposServicioNavigation { get; set; } = null!;
}
