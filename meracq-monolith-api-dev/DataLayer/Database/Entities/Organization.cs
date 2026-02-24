using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class Organization
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Url { get; set; } = null!;

    public int AppUserId { get; set; }

    public int ActiveSeats { get; set; }

    public int InactiveSeats { get; set; }

    public DateTime CreatedOn { get; set; }

    public bool IsDeleted { get; set; }

    public virtual AppUser AppUser { get; set; } = null!;

    public virtual ICollection<OrganizationCompany> OrganizationCompany { get; set; } = new List<OrganizationCompany>();

    public virtual ICollection<OrganizationMember> OrganizationMember { get; set; } = new List<OrganizationMember>();

    public virtual ICollection<OrganizationTeam> OrganizationTeam { get; set; } = new List<OrganizationTeam>();
}
