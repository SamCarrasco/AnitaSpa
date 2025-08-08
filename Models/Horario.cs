using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Horario
{
    public int Id { get; set; }

    public TimeOnly Horainicio { get; set; }

    public TimeOnly Horafin { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<Horadoctor> Horadoctors { get; set; } = new List<Horadoctor>();
}
