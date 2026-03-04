using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class Deal
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public int OrganizationMemberId { get; set; }

    public int OrganizationCompanyId { get; set; }

    public string? SellerName { get; set; }

    public int DealPriorityId { get; set; }

    public int DealIndustryId { get; set; }

    public int DealProgressId { get; set; }

    public int DealStatusId { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateOnly TargetCloseDate { get; set; }

    public long EvRangeLow { get; set; }

    public long EvRangeHigh { get; set; }

    public virtual DealIndustry DealIndustry { get; set; } = null!;

    public virtual ICollection<DealMilestone> DealMilestone { get; set; } = new List<DealMilestone>();

    public virtual DealPriority DealPriority { get; set; } = null!;

    public virtual DealProgress DealProgress { get; set; } = null!;

    public virtual DealStatus DealStatus { get; set; } = null!;

    public virtual ICollection<DealUser> DealUser { get; set; } = new List<DealUser>();

    public virtual OrganizationCompany OrganizationCompany { get; set; } = null!;

    public virtual OrganizationMember OrganizationMember { get; set; } = null!;
}
