using System;
using System.Collections.Generic;

namespace AnitaSpa.Models;

public partial class Horadoctor
{
    public int IdHorario { get; set; }

    public int IdDoctor { get; set; }

    public int IdDia { get; set; }

    public virtual Doctor IdDoctorNavigation { get; set; } = null!;

    public virtual Horario IdHorarioNavigation { get; set; } = null!;
}
