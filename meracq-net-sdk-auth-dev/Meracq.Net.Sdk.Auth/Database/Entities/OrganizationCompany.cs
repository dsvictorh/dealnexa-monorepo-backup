using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class OrganizationCompany
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int OrganizationId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Deal> Deal { get; set; } = new List<Deal>();

    public virtual Organization Organization { get; set; } = null!;

    public virtual ICollection<OrganizationCompanyMember> OrganizationCompanyMember { get; set; } = new List<OrganizationCompanyMember>();

    public virtual ICollection<OrganizationCompanyTeam> OrganizationCompanyTeam { get; set; } = new List<OrganizationCompanyTeam>();
}
