using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class Products
{
    public long Id { get; set; }

    public string ProductName { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SalePrice { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<OfferProducts> OfferProducts { get; set; } = new List<OfferProducts>();
}
