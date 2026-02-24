using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class DealPriority
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Deal> Deal { get; set; } = new List<Deal>();
}
