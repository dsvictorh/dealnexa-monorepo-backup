using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class OrganizationTeamMember
{
    public long Id { get; set; }

    public long OrganizationTeamId { get; set; }

    public long OrganizationMemberId { get; set; }

    public long CompanyRoleId { get; set; }

    public virtual OrganizationMember OrganizationMember { get; set; } = null!;
}
