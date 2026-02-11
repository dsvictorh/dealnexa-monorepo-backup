using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class DealPermission
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public long DealPermissionCategoryId { get; set; }

    public virtual ICollection<DealUserPermission> DealUserPermission { get; set; } = new List<DealUserPermission>();
}
