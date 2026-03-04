using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class DealMilestone
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string Notes { get; set; } = null!;

    public DateOnly DueDate { get; set; }

    public int DealMilestoneStatusId { get; set; }

    public int UpdatedByAppUserId { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long DealId { get; set; }

    public virtual Deal Deal { get; set; } = null!;

    public virtual DealMilestoneStatus DealMilestoneStatus { get; set; } = null!;

    public virtual AppUser UpdatedByAppUser { get; set; } = null!;
}
