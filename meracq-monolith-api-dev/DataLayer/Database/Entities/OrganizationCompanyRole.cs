using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class OrganizationCompanyRole
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<OrganizationCompanyMember> OrganizationCompanyMember { get; set; } = new List<OrganizationCompanyMember>();

    public virtual ICollection<OrganizationTeamMember> OrganizationTeamMember { get; set; } = new List<OrganizationTeamMember>();
}
