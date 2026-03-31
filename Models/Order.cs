using System;
using System.Collections.Generic;

namespace mur.Models;

public partial class Order
{
    public int Orderid { get; set; }

    public int Ordernumber { get; set; }

    public DateOnly Orderdate { get; set; }

    public DateOnly Deliverydate { get; set; }

    public int Pickuppointid { get; set; }

    public int Userid { get; set; }

    public string Pickupcode { get; set; } = null!;

    public string Status { get; set; } = null!;

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual Pickuppoint Pickuppoint { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
