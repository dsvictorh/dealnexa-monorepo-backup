using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class OrganizationCompanyMember
{
    public int Id { get; set; }

    public int OrganizationCompanyId { get; set; }

    public int OrganizationMemberId { get; set; }

    public int OrganizationCompanyRoleId { get; set; }

    public virtual OrganizationCompany OrganizationCompany { get; set; } = null!;

    public virtual OrganizationCompanyRole OrganizationCompanyRole { get; set; } = null!;

    public virtual OrganizationMember OrganizationMember { get; set; } = null!;
}
