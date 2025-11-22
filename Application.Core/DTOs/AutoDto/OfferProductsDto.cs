using Core.DTOs;
   using System;
using System.Collections.Generic;

namespace Application.Core.DTOs;

public partial class OfferProductsDto : EntityDto
{
    

    public long OfferId { get; set; }

    public long ProductId { get; set; }

    public int Quantity { get; set; }

    public virtual OffersDto Offer { get; set; }

    public virtual ProductsDto Product { get; set; }
}
