using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class KedvencAlbumok
{
    public uint FelhasznaloId { get; set; }

    public uint AlbumId { get; set; }

    public byte Pozicio { get; set; }

    public DateTime Hozzaadva { get; set; }

    public virtual Albumok Album { get; set; } = null!;

    public virtual Felhasznalok Felhasznalo { get; set; } = null!;
}
