using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Compra
{
    public int Id { get; set; }

    public decimal CantidadPuntos { get; set; }

    public decimal Precio { get; set; }

    public decimal PuntosCompartir { get; set; }

    public string Estado { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string? Comprobante { get; set; }

    public int IdPaquetesofertapuntos { get; set; }

    public int IdCliente { get; set; }

    public int IdPersonal { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Paqueteofertapunto IdPaquetesofertapuntosNavigation { get; set; } = null!;

    public virtual Personal IdPersonalNavigation { get; set; } = null!;
}
