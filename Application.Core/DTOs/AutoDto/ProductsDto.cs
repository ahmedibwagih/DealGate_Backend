using Core.DTOs;
   using System;
using System.Collections.Generic;

namespace Application.Core.DTOs;

public partial class ProductsDto : EntityDto
{
    

    public string ProductName { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SalePrice { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<OfferProductsDto> OfferProducts { get; set; } = new List<OfferProductsDto>();
}
