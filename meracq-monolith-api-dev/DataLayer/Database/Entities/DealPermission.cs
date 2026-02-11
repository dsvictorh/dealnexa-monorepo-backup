using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class DealPermission
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public long DealPermissionCategoryId { get; set; }

    public virtual DealPermissionCategory DealPermissionCategory { get; set; } = null!;

    public virtual ICollection<DealUserPermission> DealUserPermission { get; set; } = new List<DealUserPermission>();
}
