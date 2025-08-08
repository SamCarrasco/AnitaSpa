using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Tiposervicio
{
    public int Id { get; set; }

    public string Tipo { get; set; } = null!;

    public decimal Costopuntos { get; set; }

    public string? Descripcion { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
}
