using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Persona
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string ApPaterno { get; set; } = null!;

    public string ApMaterno { get; set; } = null!;

    public string Genero { get; set; } = null!;

    public string Celular { get; set; } = null!;

    public string? Direccion { get; set; }

    public string Tipopersona { get; set; } = null!;

    public virtual Cliente? Cliente { get; set; }

    public virtual Doctor? Doctor { get; set; }

    public virtual Personal? Personal { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
