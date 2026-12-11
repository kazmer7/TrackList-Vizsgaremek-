using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class ZeneszamErtekelesek
{
    public uint FelhasznaloId { get; set; }

    public uint ZeneszamId { get; set; }

    public byte Pontszam { get; set; }

    public DateTime Letrehozva { get; set; }

    public virtual Felhasznalok Felhasznalo { get; set; } = null!;

    public virtual Zeneszamok Zeneszam { get; set; } = null!;
}
