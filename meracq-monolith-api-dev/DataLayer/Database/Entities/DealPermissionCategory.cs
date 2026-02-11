using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class DealPermissionCategory
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<DealPermission> DealPermission { get; set; } = new List<DealPermission>();
}
