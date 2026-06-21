using System;
using System.Collections.Generic;

namespace Parik1;

public partial class Appointment
{
    public int Id { get; set; }

    public int MasterId { get; set; }

    public int? HairstyleId { get; set; }

    public string ClientName { get; set; } = null!;

    public DateTime DateTime { get; set; }

    public virtual Hairstyle? Hairstyle { get; set; }

    public virtual Master Master { get; set; } = null!;
}
