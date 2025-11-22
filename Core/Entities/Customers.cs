using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class Customers
{
    public long Id { get; set; }

    public string Name { get; set; }

    public string Phone { get; set; }

    public long RegionId { get; set; }

    public string Address { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Orders> Orders { get; set; } = new List<Orders>();

    public virtual Regions Region { get; set; }
}
