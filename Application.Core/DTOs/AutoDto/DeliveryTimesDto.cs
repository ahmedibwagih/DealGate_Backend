using Core.DTOs;
   using System;
using System.Collections.Generic;

namespace  Application.Core.DTOs;

public partial class DeliveryTimesDto : EntityDto
{
    

    public string TimeLabel { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<OrdersDto> Orders { get; set; } = new List<OrdersDto>();
}
