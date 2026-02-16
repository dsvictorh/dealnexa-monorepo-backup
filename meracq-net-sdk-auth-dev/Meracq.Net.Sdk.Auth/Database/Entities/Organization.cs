using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class Organization
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Url { get; set; } = null!;

    public int AppUserId { get; set; }

    public int ActiveSeats { get; set; }

    public int InactiveSeats { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual AppUser AppUser { get; set; } = null!;

    public virtual ICollection<Company> Company { get; set; } = new List<Company>();

    public virtual ICollection<OrganizationMember> OrganizationMember { get; set; } = new List<OrganizationMember>();
}
