using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class TrackRating
{
    public uint UserId { get; set; }

    public uint TrackId { get; set; }

    public byte Rating { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Track Track { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
