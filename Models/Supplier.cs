using System;
using System.Collections.Generic;

namespace mur.Models;

public partial class Supplier
{
    public int Supplierid { get; set; }

    public string Suppliername { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
