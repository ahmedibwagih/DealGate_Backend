using Core.DTOs;
   using System;
using System.Collections.Generic;

namespace Application.Core.DTOs;

public partial class CustomersDto : EntityDto
{
    

    public string Name { get; set; }

    public string Phone { get; set; }

    public long RegionId { get; set; }

    public string Address { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<OrdersDto> Orders { get; set; } = new List<OrdersDto>();

    public virtual RegionsDto Region { get; set; }
}
