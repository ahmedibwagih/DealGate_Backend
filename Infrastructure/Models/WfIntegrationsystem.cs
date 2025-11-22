using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class WfIntegrationsystem
{
    public long Id { get; set; }

    public string IntegrationSystemName { get; set; }

    public string Description { get; set; }
}
