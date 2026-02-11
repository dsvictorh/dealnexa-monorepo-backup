using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class OrganizationRole
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<OrganizationMember> OrganizationMember { get; set; } = new List<OrganizationMember>();
}
