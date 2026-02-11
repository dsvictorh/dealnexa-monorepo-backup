using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class Deal
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public long OrganizationMemberId { get; set; }

    public long CompanyId { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<DealUser> DealUser { get; set; } = new List<DealUser>();

    public virtual OrganizationMember OrganizationMember { get; set; } = null!;
}
