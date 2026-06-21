using System;
using System.Collections.Generic;

namespace Parik1;

public partial class Master
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
