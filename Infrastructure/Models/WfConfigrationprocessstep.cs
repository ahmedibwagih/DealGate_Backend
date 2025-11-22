using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class WfConfigrationprocessstep
{
    public long Id { get; set; }

    public long? ProcessId { get; set; }

    public int? StepNo { get; set; }

    public string Action1 { get; set; }

    public string Action2 { get; set; }

    public string Action3 { get; set; }

    public string Action4 { get; set; }

    public string Action5 { get; set; }

    public string Action6 { get; set; }

    public string NextStep1 { get; set; }

    public string NextStep2 { get; set; }

    public string NextStep3 { get; set; }

    public string NextStep4 { get; set; }

    public string NextStep5 { get; set; }

    public string NextStep6 { get; set; }

    public long? GroupId { get; set; }

    public long? IntegrationStatusId { get; set; }

    public string IntegrationUrl { get; set; }

    public string IntegrationPostUrl1 { get; set; }

    public string IntegrationPostUrl2 { get; set; }

    public string IntegrationPostUrl3 { get; set; }

    public string IntegrationPostUrl4 { get; set; }

    public string IntegrationPostUrl5 { get; set; }

    public string IntegrationPostUrl6 { get; set; }

    public long? StepTypeId { get; set; }
}
