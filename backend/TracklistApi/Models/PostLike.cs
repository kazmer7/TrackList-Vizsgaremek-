using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class PostLike
{
    public uint UserId { get; set; }

    public uint PostId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Post Post { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
