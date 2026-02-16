using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class DealPermission
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int DealPermissionCategoryId { get; set; }

    public virtual ICollection<DealUserPermission> DealUserPermission { get; set; } = new List<DealUserPermission>();
}
