using Core.DTOs;
   using System;
using System.Collections.Generic;

namespace Application.Core.DTOs;

public partial class OrdersDto : EntityDto
{
    

    public long CustomerId { get; set; }

    public long DeliveryTimeId { get; set; }

    public DateTime? OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; }

    public virtual CustomersDto Customer { get; set; }

    public virtual DeliveryTimesDto DeliveryTime { get; set; }

    public virtual ICollection<OrderItemsDto> OrderItems { get; set; } = new List<OrderItemsDto>();
}
