using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Citum
{
    public int Id { get; set; }

    public DateTime FechaHora { get; set; }

    public string Estado { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int IdCliente { get; set; }

    public int IdDoctor { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Doctor IdDoctorNavigation { get; set; } = null!;

    public virtual ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
}
