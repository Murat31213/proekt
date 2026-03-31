using System;
using System.Collections.Generic;

namespace mur.Models;

public partial class Product
{
    public int Productid { get; set; }

    public string Article { get; set; } = null!;

    public string Productname { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public decimal Price { get; set; }

    public int Supplierid { get; set; }

    public int Manufacturerid { get; set; }

    public int Categoryid { get; set; }

    public int? Discount { get; set; }

    public int? Stockquantity { get; set; }

    public string? Description { get; set; }

    public string? Photo { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual Supplier Supplier { get; set; } = null!;
}
