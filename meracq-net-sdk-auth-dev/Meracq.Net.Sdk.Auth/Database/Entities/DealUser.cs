using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class DealUser
{
    public long Id { get; set; }

    public int AppUserId { get; set; }

    public long DealId { get; set; }

    public virtual AppUser AppUser { get; set; } = null!;

    public virtual Deal Deal { get; set; } = null!;

    public virtual ICollection<DealUserPermission> DealUserPermission { get; set; } = new List<DealUserPermission>();
}
