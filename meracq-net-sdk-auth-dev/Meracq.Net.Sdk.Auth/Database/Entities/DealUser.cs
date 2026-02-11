using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class DealUser
{
    public long Id { get; set; }

    public string InternalUsername { get; set; } = null!;

    public string AuthId { get; set; } = null!;

    public string AuthName { get; set; } = null!;

    public string AuthEmail { get; set; } = null!;

    public long DealId { get; set; }

    public virtual Deal Deal { get; set; } = null!;

    public virtual ICollection<DealUserPermission> DealUserPermission { get; set; } = new List<DealUserPermission>();
}
