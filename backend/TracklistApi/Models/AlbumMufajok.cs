using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class AlbumMufajok
{
    public uint AlbumId { get; set; }

    public uint MufajId { get; set; }

    public uint Szavazat { get; set; }

    public virtual Albumok Album { get; set; } = null!;

    public virtual Mufajok Mufaj { get; set; } = null!;
}
