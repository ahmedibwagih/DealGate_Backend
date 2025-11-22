using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class Regions
{
    public long Id { get; set; }

    public string RegionName { get; set; }

    public virtual ICollection<Customers> Customers { get; set; } = new List<Customers>();

    public virtual ICollection<OfferRegions> OfferRegions { get; set; } = new List<OfferRegions>();
}
