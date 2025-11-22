using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class OrderItems
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    public long OfferId { get; set; }

    public int Quantity { get; set; }

    public decimal PriceAtOrder { get; set; }

    public virtual Offers Offer { get; set; }

    public virtual Orders Order { get; set; }
}
