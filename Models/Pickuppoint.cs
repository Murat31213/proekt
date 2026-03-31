using System;
using System.Collections.Generic;

namespace mur.Models;

public partial class Pickuppoint
{
    public int Pointid { get; set; }

    public string Address { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
