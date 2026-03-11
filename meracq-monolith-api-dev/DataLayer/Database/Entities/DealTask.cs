using System;
using System.Collections.Generic;

namespace DataLayer.Database.Entities;

public partial class DealTask
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Notes { get; set; }

    public DateOnly DueDate { get; set; }

    public int DealTaskStatusId { get; set; }

    public int UpdatedByAppUserId { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long DealId { get; set; }

    public int? AppUserId { get; set; }

    public virtual AppUser? AppUser { get; set; }

    public virtual Deal Deal { get; set; } = null!;

    public virtual DealTaskStatus DealTaskStatus { get; set; } = null!;

    public virtual AppUser UpdatedByAppUser { get; set; } = null!;
}
