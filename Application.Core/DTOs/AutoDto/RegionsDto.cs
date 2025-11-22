using Core.DTOs;
   using System;
using System.Collections.Generic;

namespace Application.Core.DTOs;

public partial class RegionsDto : EntityDto
{
    

    public string RegionName { get; set; }

    public virtual ICollection<CustomersDto> Customers { get; set; } = new List<CustomersDto>();

    public virtual ICollection<OfferRegionsDto> OfferRegions { get; set; } = new List<OfferRegionsDto>();
}
