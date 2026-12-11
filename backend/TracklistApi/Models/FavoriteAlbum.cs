using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class FavoriteAlbum
{
    public uint UserId { get; set; }

    public uint AlbumId { get; set; }

    public byte Position { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Album Album { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
