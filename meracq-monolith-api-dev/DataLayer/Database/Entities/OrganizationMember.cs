using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class OrganizationMember
{
    public long Id { get; set; }

    public string InternalUsername { get; set; } = null!;

    public string AuthId { get; set; } = null!;

    public string AuthName { get; set; } = null!;

    public string AuthEmail { get; set; } = null!;

    public long OrganizationId { get; set; }

    public long OrganizationRoleId { get; set; }

    public bool? IsSuspended { get; set; }

    public virtual ICollection<CompanyMember> CompanyMember { get; set; } = new List<CompanyMember>();

    public virtual ICollection<Deal> Deal { get; set; } = new List<Deal>();

    public virtual Organization Organization { get; set; } = null!;

    public virtual OrganizationRole OrganizationRole { get; set; } = null!;

    public virtual ICollection<OrganizationTeamMember> OrganizationTeamMember { get; set; } = new List<OrganizationTeamMember>();
}
