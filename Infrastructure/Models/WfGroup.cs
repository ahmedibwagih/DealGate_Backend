using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class WfGroup
{
    public long Id { get; set; }

    public string GroupName { get; set; }

    public long? SysId { get; set; }
}
