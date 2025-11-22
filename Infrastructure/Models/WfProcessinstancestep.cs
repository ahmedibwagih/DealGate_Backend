using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class WfProcessinstancestep
{
    public long Id { get; set; }

    public long? ProcessInstanceId { get; set; }

    public long? UserId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string RequiredKeyValues { get; set; }

    public string Action { get; set; }

    public bool? IsFinished { get; set; }

    public long? ConfigProcStepId { get; set; }

    public string DesignLocation { get; set; }
}
