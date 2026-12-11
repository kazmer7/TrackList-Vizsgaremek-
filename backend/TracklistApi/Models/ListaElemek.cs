using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class ListaElemek
{
    public uint ListaId { get; set; }

    public uint AlbumId { get; set; }

    public ushort Pozicio { get; set; }

    public string? Megjegyzes { get; set; }

    public DateTime Hozzaadva { get; set; }

    public virtual Albumok Album { get; set; } = null!;

    public virtual Listak Lista { get; set; } = null!;
}
