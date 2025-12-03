using System;
using System.Collections.Generic;

namespace DataLayer.Entity.Models;

public partial class Migrations
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime RunOn { get; set; }
}
