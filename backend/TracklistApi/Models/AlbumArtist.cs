using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class AlbumArtist
{
    public uint AlbumId { get; set; }

    public byte Position { get; set; }

    public uint ArtistId { get; set; }

    public string CreditedName { get; set; } = null!;

    public string JoinPhrase { get; set; } = null!;

    public virtual Album Album { get; set; } = null!;

    public virtual Artist Artist { get; set; } = null!;
}
