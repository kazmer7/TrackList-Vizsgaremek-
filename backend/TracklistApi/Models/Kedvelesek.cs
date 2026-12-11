using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Kedvelesek
{
    public uint FelhasznaloId { get; set; }

    public uint BejegyzesId { get; set; }

    public DateTime Letrehozva { get; set; }

    public virtual Bejegyzesek Bejegyzes { get; set; } = null!;

    public virtual Felhasznalok Felhasznalo { get; set; } = null!;
}
