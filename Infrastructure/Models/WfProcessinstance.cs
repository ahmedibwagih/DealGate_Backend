using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class WfProcessinstance
{
    public long Id { get; set; }

    public long? ProcessId { get; set; }

    public long? UserId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool? IsActive { get; set; }

    public string KeyValues { get; set; }
}
