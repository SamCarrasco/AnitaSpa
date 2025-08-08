using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Cliente
{
    public int Id { get; set; }

    public DateTime? FechaNac { get; set; }

    public decimal StockPuntos { get; set; }

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();

    public virtual Persona IdNavigation { get; set; } = null!;

    public virtual ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
}
