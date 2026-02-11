using System;
using System.Collections.Generic;

namespace Meracq.Net.Sdk.Auth.Database.Entities;

public partial class DealUserPermission
{
    public long Id { get; set; }

    public long DealUserId { get; set; }

    public long DealPermissionId { get; set; }

    public virtual DealPermission DealPermission { get; set; } = null!;

    public virtual DealUser DealUser { get; set; } = null!;
}
