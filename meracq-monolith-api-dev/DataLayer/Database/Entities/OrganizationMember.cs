using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class OrganizationMember
{
    public int Id { get; set; }

    public int AppUserId { get; set; }

    public int OrganizationId { get; set; }

    public int OrganizationRoleId { get; set; }

    public bool IsSuspended { get; set; }

    public virtual AppUser AppUser { get; set; } = null!;

    public virtual ICollection<Deal> Deal { get; set; } = new List<Deal>();

    public virtual Organization Organization { get; set; } = null!;

    public virtual ICollection<OrganizationCompanyMember> OrganizationCompanyMember { get; set; } = new List<OrganizationCompanyMember>();

    public virtual OrganizationRole OrganizationRole { get; set; } = null!;

    public virtual ICollection<OrganizationTeamMember> OrganizationTeamMember { get; set; } = new List<OrganizationTeamMember>();
}
