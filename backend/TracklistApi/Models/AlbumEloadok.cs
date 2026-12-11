using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class AlbumEloadok
{
    public uint AlbumId { get; set; }

    public byte Pozicio { get; set; }

    public uint EloadoId { get; set; }

    public string Kreditnev { get; set; } = null!;

    public string Osszekoto { get; set; } = null!;

    public virtual Albumok Album { get; set; } = null!;

    public virtual Eloadok Eloado { get; set; } = null!;
}
