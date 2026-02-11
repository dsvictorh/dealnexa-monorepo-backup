using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class CompanyTeam
{
    public long Id { get; set; }

    public long CompanyId { get; set; }

    public long OrganizationTeamId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual OrganizationTeam OrganizationTeam { get; set; } = null!;
}
