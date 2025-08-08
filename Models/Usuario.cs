using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string? Password { get; set; }

    public string Estado { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public virtual Persona IdNavigation { get; set; } = null!;

    public virtual ICollection<Log> Logs { get; set; } = new List<Log>();
}
