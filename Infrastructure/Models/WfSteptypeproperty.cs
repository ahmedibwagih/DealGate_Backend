using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class WfSteptypeproperty
{
    public long Id { get; set; }

    public long? StepTypeId { get; set; }

    public string StepTypePropName { get; set; }

    public string StepTypePropType { get; set; }

    public string IntegrationUrl { get; set; }
}
