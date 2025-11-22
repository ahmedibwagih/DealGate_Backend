using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class OfferRegions
{
    public long Id { get; set; }

    public long OfferId { get; set; }

    public long RegionId { get; set; }

    public decimal? PriceForRegion { get; set; }

    public bool? IsAvailable { get; set; }

    public virtual Offers Offer { get; set; }

    public virtual Regions Region { get; set; }
}
