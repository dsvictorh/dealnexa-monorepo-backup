using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class OrganizationTeamMember
{
    public int Id { get; set; }

    public int OrganizationTeamId { get; set; }

    public int OrganizationMemberId { get; set; }

    public int OrganizationCompanyRoleId { get; set; }

    public virtual OrganizationMember OrganizationMember { get; set; } = null!;
}
