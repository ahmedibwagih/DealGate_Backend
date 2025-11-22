using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class Offers
{
    public long Id { get; set; }

    public string OfferName { get; set; }

    public string Description { get; set; }

    public decimal? BasePrice { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<OfferProducts> OfferProducts { get; set; } = new List<OfferProducts>();

    public virtual ICollection<OfferRegions> OfferRegions { get; set; } = new List<OfferRegions>();

    public virtual ICollection<OrderItems> OrderItems { get; set; } = new List<OrderItems>();
}
