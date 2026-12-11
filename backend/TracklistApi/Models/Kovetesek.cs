using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Kovetesek
{
    public uint KovetoId { get; set; }

    public uint KovetettId { get; set; }

    public DateTime Letrehozva { get; set; }

    public virtual Felhasznalok Kovetett { get; set; } = null!;

    public virtual Felhasznalok Koveto { get; set; } = null!;
}
