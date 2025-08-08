using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Distribucionpunto
{
    public int Id { get; set; }

    public decimal Puntos { get; set; }

    public string Estado { get; set; } = null!;

    public DateTime FechaHora { get; set; }

    public int IdCompra { get; set; }

    public int IdCliente { get; set; }

    public virtual Personal IdNavigation { get; set; } = null!;
}
