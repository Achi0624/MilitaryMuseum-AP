using System;
using System.Collections.Generic;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models;

public class CaseCategory : EntityBase
{
    public string Name { get; set; }

    public int CsType { get; set; }

    public bool IsPublished { get; set; }

    public bool IsDeleted { get; set; }

    public long? CreatedById { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? LatestUpdatedOn { get; set; }

    public long? LatestUpdatedById { get; set; }
}
