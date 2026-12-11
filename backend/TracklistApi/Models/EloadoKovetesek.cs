using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class EloadoKovetesek
{
    public uint FelhasznaloId { get; set; }

    public uint EloadoId { get; set; }

    public DateTime Letrehozva { get; set; }

    public virtual Eloadok Eloado { get; set; } = null!;

    public virtual Felhasznalok Felhasznalo { get; set; } = null!;
}
