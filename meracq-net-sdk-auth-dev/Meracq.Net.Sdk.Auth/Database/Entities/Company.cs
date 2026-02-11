using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class Company
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string Url { get; set; } = null!;

    public long OrganizationId { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual ICollection<CompanyMember> CompanyMember { get; set; } = new List<CompanyMember>();

    public virtual ICollection<CompanyTeam> CompanyTeam { get; set; } = new List<CompanyTeam>();

    public virtual ICollection<Deal> Deal { get; set; } = new List<Deal>();

    public virtual Organization Organization { get; set; } = null!;
}
