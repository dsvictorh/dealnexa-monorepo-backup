using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class OrganizationTeamMember
{
    public int Id { get; set; }

    public int OrganizationTeamId { get; set; }

    public int OrganizationMemberId { get; set; }

    public int OrganizationCompanyRoleId { get; set; }

    public virtual OrganizationCompanyRole OrganizationCompanyRole { get; set; } = null!;

    public virtual OrganizationMember OrganizationMember { get; set; } = null!;

    public virtual OrganizationTeam OrganizationTeam { get; set; } = null!;
}
