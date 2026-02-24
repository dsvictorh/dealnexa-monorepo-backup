using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class OrganizationTeam
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int OrganizationId { get; set; }

    public virtual Organization Organization { get; set; } = null!;

    public virtual ICollection<OrganizationCompanyTeam> OrganizationCompanyTeam { get; set; } = new List<OrganizationCompanyTeam>();

    public virtual ICollection<OrganizationTeamMember> OrganizationTeamMember { get; set; } = new List<OrganizationTeamMember>();
}
