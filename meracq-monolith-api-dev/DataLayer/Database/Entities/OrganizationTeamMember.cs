using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class OrganizationTeamMember
{
    public long Id { get; set; }

    public long OrganizationTeamId { get; set; }

    public long OrganizationMemberId { get; set; }

    public long CompanyRoleId { get; set; }

    public virtual CompanyRole CompanyRole { get; set; } = null!;

    public virtual OrganizationMember OrganizationMember { get; set; } = null!;

    public virtual OrganizationTeam OrganizationTeam { get; set; } = null!;
}
