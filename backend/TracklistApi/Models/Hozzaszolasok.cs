using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Hozzaszolasok
{
    public uint Id { get; set; }

    public uint BejegyzesId { get; set; }

    public uint FelhasznaloId { get; set; }

    public string Szoveg { get; set; } = null!;

    public bool Rejtett { get; set; }

    public DateTime Letrehozva { get; set; }

    public virtual Bejegyzesek Bejegyzes { get; set; } = null!;

    public virtual ICollection<Bejelentesek> Bejelentesek { get; set; } = new List<Bejelentesek>();

    public virtual Felhasznalok Felhasznalo { get; set; } = null!;
}
