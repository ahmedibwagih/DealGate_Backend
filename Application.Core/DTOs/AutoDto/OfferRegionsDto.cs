using Core.DTOs;
   using System;
using System.Collections.Generic;

namespace Application.Core.DTOs;

public partial class OfferRegionsDto : EntityDto
{
    

    public long OfferId { get; set; }

    public long RegionId { get; set; }

    public decimal? PriceForRegion { get; set; }

    public bool? IsAvailable { get; set; }

    public virtual OffersDto Offer { get; set; }

    public virtual RegionsDto Region { get; set; }
}
