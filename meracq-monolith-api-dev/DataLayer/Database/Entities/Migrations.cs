using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class Migrations
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime RunOn { get; set; }
}
