using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Ertekelesek
{
    public uint Id { get; set; }

    public uint FelhasznaloId { get; set; }

    public uint AlbumId { get; set; }

    public byte Pontszam { get; set; }

    public string? Velemeny { get; set; }

    public bool Rejtett { get; set; }

    public DateTime Letrehozva { get; set; }

    public DateTime? Modositva { get; set; }

    public virtual Albumok Album { get; set; } = null!;

    public virtual ICollection<Bejegyzesek> Bejegyzesek { get; set; } = new List<Bejegyzesek>();

    public virtual ICollection<Bejelentesek> Bejelentesek { get; set; } = new List<Bejelentesek>();

    public virtual Felhasznalok Felhasznalo { get; set; } = null!;
}
