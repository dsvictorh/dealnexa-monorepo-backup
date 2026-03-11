using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class AppUser
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string AuthId { get; set; } = null!;

    public string AuthName { get; set; } = null!;

    public string AuthEmail { get; set; } = null!;

    public virtual ICollection<DealTask> DealTaskAppUser { get; set; } = new List<DealTask>();

    public virtual ICollection<DealTask> DealTaskUpdatedByAppUser { get; set; } = new List<DealTask>();

    public virtual ICollection<DealUser> DealUser { get; set; } = new List<DealUser>();

    public virtual ICollection<Organization> Organization { get; set; } = new List<Organization>();

    public virtual ICollection<OrganizationMember> OrganizationMember { get; set; } = new List<OrganizationMember>();
}
