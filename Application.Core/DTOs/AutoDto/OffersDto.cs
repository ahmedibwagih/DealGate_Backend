using Core.DTOs;
   using System;
using System.Collections.Generic;

namespace Application.Core.DTOs;

public partial class OffersDto : EntityDto
{
    

    public string OfferName { get; set; }

    public string Description { get; set; }

    public decimal? BasePrice { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<OfferProductsDto> OfferProducts { get; set; } = new List<OfferProductsDto>();

    public virtual ICollection<OfferRegionsDto> OfferRegions { get; set; } = new List<OfferRegionsDto>();

    public virtual ICollection<OrderItemsDto> OrderItems { get; set; } = new List<OrderItemsDto>();
}
