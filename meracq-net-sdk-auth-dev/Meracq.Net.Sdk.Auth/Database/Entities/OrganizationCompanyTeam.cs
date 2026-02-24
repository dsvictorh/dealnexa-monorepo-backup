using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class OrganizationCompanyTeam
{
    public int Id { get; set; }

    public int OrganizationCompanyId { get; set; }

    public int OrganizationTeamId { get; set; }

    public virtual OrganizationCompany OrganizationCompany { get; set; } = null!;
}
