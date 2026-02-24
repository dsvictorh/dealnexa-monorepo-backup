using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class OrganizationCompanyTeam
{
    public int Id { get; set; }

    public int OrganizationCompanyId { get; set; }

    public int OrganizationTeamId { get; set; }

    public virtual OrganizationCompany OrganizationCompany { get; set; } = null!;

    public virtual OrganizationTeam OrganizationTeam { get; set; } = null!;
}
