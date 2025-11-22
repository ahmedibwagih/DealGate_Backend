using Core.DTOs;
   using System;
using System.Collections.Generic;

namespace Application.Core.DTOs;

public partial class OrderItemsDto : EntityDto
{
    

    public long OrderId { get; set; }

    public long OfferId { get; set; }

    public int Quantity { get; set; }

    public decimal PriceAtOrder { get; set; }

    public virtual OffersDto Offer { get; set; }

    public virtual OrdersDto Order { get; set; }
}
