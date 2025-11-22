using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class WfProcess
{
    public long Id { get; set; }

    public string ProcessName { get; set; }

    public string Description { get; set; }

    public string DesignJson { get; set; }

    public long? SysId { get; set; }

    public DateTime? ProcessDate { get; set; }

    public bool? IsActive { get; set; }

    public long? ProcessTypeId { get; set; }
}
