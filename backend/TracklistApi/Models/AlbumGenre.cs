using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class AlbumGenre
{
    public uint AlbumId { get; set; }

    public uint GenreId { get; set; }

    public uint VoteCount { get; set; }

    public virtual Album Album { get; set; } = null!;

    public virtual Genre Genre { get; set; } = null!;
}
