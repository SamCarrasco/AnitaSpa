using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Personal
{
    public int Id { get; set; }

    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();

    public virtual Distribucionpunto? Distribucionpunto { get; set; }

    public virtual Persona IdNavigation { get; set; } = null!;
}
