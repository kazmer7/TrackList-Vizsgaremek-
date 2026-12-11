using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Eloadok
{
    public uint Id { get; set; }

    public Guid Mbid { get; set; }

    public string Nev { get; set; } = null!;

    public string? RendezesiNev { get; set; }

    public string? Tipus { get; set; }

    public string? Orszag { get; set; }

    public string? Egyertelmusito { get; set; }

    public string? Leiras { get; set; }

    public DateTime? MbFrissitve { get; set; }

    public virtual ICollection<AlbumEloadok> AlbumEloadok { get; set; } = new List<AlbumEloadok>();

    public virtual ICollection<EloadoKovetesek> EloadoKovetesek { get; set; } = new List<EloadoKovetesek>();
}
