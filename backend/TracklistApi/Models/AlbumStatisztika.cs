using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class AlbumStatisztika
{
    public uint AlbumId { get; set; }

    public long ErtekelesekSzama { get; set; }

    public decimal? Atlag { get; set; }

    public decimal? VelemenyekSzama { get; set; }
}
