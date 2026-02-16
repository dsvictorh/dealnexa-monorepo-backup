using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class CompanyTeam
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int OrganizationTeamId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
