using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class CompanyMember
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int OrganizationMemberId { get; set; }

    public int CompanyRoleId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual CompanyRole CompanyRole { get; set; } = null!;

    public virtual OrganizationMember OrganizationMember { get; set; } = null!;
}
