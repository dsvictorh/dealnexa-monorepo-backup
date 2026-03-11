using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class DealTaskStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<DealTask> DealTask { get; set; } = new List<DealTask>();
}
