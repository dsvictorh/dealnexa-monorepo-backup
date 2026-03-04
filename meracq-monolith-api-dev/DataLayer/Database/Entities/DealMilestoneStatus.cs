using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class DealMilestoneStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<DealMilestone> DealMilestone { get; set; } = new List<DealMilestone>();
}
