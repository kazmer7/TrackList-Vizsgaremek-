using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Bejegyzesek
{
    public uint Id { get; set; }

    public uint FelhasznaloId { get; set; }

    public string Tipus { get; set; } = null!;

    public string? Szoveg { get; set; }

    public uint? AlbumId { get; set; }

    public uint? ErtekelesId { get; set; }

    public uint? ListaId { get; set; }

    public bool Rejtett { get; set; }

    public DateTime Letrehozva { get; set; }

    public virtual Albumok? Album { get; set; }

    public virtual ICollection<Bejelentesek> Bejelentesek { get; set; } = new List<Bejelentesek>();

    public virtual Ertekelesek? Ertekeles { get; set; }

    public virtual Felhasznalok Felhasznalo { get; set; } = null!;

    public virtual ICollection<Hozzaszolasok> Hozzaszolasok { get; set; } = new List<Hozzaszolasok>();

    public virtual ICollection<Kedvelesek> Kedvelesek { get; set; } = new List<Kedvelesek>();

    public virtual Listak? Lista { get; set; }
}
