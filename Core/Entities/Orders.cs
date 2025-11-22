using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class Orders
{
    public long Id { get; set; }

    public long CustomerId { get; set; }

    public long DeliveryTimeId { get; set; }

    public DateTime? OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; }

    public virtual Customers Customer { get; set; }

    public virtual DeliveryTimes DeliveryTime { get; set; }

    public virtual ICollection<OrderItems> OrderItems { get; set; } = new List<OrderItems>();
}
