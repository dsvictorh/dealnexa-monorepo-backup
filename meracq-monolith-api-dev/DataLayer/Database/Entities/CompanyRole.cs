using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class CompanyRole
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<CompanyMember> CompanyMember { get; set; } = new List<CompanyMember>();

    public virtual ICollection<OrganizationTeamMember> OrganizationTeamMember { get; set; } = new List<OrganizationTeamMember>();
}
