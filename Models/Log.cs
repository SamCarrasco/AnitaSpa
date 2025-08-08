using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Log
{
    public int Id { get; set; }

    public DateTime? FechaHora { get; set; }

    public int UsuarioId { get; set; }

    public string Accion { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? TablaAfectada { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
