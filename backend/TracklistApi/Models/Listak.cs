using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Listak
{
    public uint Id { get; set; }

    public uint FelhasznaloId { get; set; }

    public string Cim { get; set; } = null!;

    public string? Leiras { get; set; }

    public bool? Publikus { get; set; }

    public bool Rangsorolt { get; set; }

    public DateTime Letrehozva { get; set; }

    public DateTime? Modositva { get; set; }

    public virtual ICollection<Bejegyzesek> Bejegyzesek { get; set; } = new List<Bejegyzesek>();

    public virtual Felhasznalok Felhasznalo { get; set; } = null!;

    public virtual ICollection<ListaElemek> ListaElemek { get; set; } = new List<ListaElemek>();
}
