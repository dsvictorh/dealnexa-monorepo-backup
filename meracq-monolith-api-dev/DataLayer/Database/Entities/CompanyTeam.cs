using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class CompanyTeam
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int OrganizationTeamId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual OrganizationTeam OrganizationTeam { get; set; } = null!;
}
