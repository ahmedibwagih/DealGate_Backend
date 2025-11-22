using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class OfferProducts
{
    public long Id { get; set; }

    public long OfferId { get; set; }

    public long ProductId { get; set; }

    public int Quantity { get; set; }

    public virtual Offers Offer { get; set; }

    public virtual Products Product { get; set; }
}
