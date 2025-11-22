using System;
using System.Collections.Generic;

namespace  Core.Entities;

public partial class DeliveryTimes
{
    public long Id { get; set; }

    public string TimeLabel { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Orders> Orders { get; set; } = new List<Orders>();
}
