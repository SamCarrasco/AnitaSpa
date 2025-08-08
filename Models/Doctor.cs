using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Doctor
{
    public int Id { get; set; }

    public string? NroMedico { get; set; }

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    public virtual ICollection<Horadoctor> Horadoctors { get; set; } = new List<Horadoctor>();

    public virtual Persona IdNavigation { get; set; } = null!;

    public virtual ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();
}
