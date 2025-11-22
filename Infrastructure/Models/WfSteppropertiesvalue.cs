using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class WfSteppropertiesvalue
{
    public long Id { get; set; }

    public long? ProcInstanceStepId { get; set; }

    public long? StepTypePropId { get; set; }

    public string Value { get; set; }
}
