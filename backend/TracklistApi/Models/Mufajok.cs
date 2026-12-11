using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Mufajok
{
    public uint Id { get; set; }

    public Guid? Mbid { get; set; }

    public string Nev { get; set; } = null!;

    public virtual ICollection<AlbumMufajok> AlbumMufajok { get; set; } = new List<AlbumMufajok>();
}
