using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class CompanyMember
{
    public long Id { get; set; }

    public long CompanyId { get; set; }

    public long OrganizationMemberId { get; set; }

    public long CompanyRoleId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual CompanyRole CompanyRole { get; set; } = null!;

    public virtual OrganizationMember OrganizationMember { get; set; } = null!;
}
