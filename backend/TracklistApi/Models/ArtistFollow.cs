using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class ArtistFollow
{
    public uint UserId { get; set; }

    public uint ArtistId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Artist Artist { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
