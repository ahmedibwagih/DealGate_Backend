using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class WfUser
{
    public int UserId { get; set; }

    public string UserCode { get; set; }

    public string UserNameEn { get; set; }

    public string UserNameAr { get; set; }

    public string LoginName { get; set; }

    public bool IsSupervisor { get; set; }

    public int? PermissionTypeId { get; set; }

    public string ImagePath { get; set; }
}
