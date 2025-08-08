using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Paqueteofertapunto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Cantidadpuntos { get; set; }

    public decimal Precio { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();
}
