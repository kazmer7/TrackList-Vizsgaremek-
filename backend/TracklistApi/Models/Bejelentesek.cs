using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Bejelentesek
{
    public uint Id { get; set; }

    public uint? BejelentoId { get; set; }

    public string Tipus { get; set; } = null!;

    public uint? ErtekelesId { get; set; }

    public uint? BejegyzesId { get; set; }

    public uint? HozzaszolasId { get; set; }

    public uint? BejelentettFelhId { get; set; }

    public string Indok { get; set; } = null!;

    public string Allapot { get; set; } = null!;

    public uint? KezeloId { get; set; }

    public DateTime? Kezelve { get; set; }

    public DateTime Letrehozva { get; set; }

    public virtual Bejegyzesek? Bejegyzes { get; set; }

    public virtual Felhasznalok? BejelentettFelh { get; set; }

    public virtual Felhasznalok? Bejelento { get; set; }

    public virtual Ertekelesek? Ertekeles { get; set; }

    public virtual Hozzaszolasok? Hozzaszolas { get; set; }

    public virtual Felhasznalok? Kezelo { get; set; }
}
