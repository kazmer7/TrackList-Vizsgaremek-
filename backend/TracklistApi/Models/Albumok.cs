using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Albumok
{
    public uint Id { get; set; }

    public Guid Mbid { get; set; }

    public string Cim { get; set; } = null!;

    public string EloadoSzoveg { get; set; } = null!;

    public string? Tipus { get; set; }

    public string? ElsoMegjelenes { get; set; }

    public ushort? MegjelenesEve { get; set; }

    public Guid? KiadasMbid { get; set; }

    public string? BoritoUrl { get; set; }

    public DateTime? MbFrissitve { get; set; }

    public DateTime Letrehozva { get; set; }

    public virtual ICollection<AlbumEloadok> AlbumEloadok { get; set; } = new List<AlbumEloadok>();

    public virtual ICollection<AlbumMufajok> AlbumMufajok { get; set; } = new List<AlbumMufajok>();

    public virtual ICollection<Bejegyzesek> Bejegyzesek { get; set; } = new List<Bejegyzesek>();

    public virtual ICollection<Ertekelesek> Ertekelesek { get; set; } = new List<Ertekelesek>();

    public virtual ICollection<KedvencAlbumok> KedvencAlbumok { get; set; } = new List<KedvencAlbumok>();

    public virtual ICollection<ListaElemek> ListaElemek { get; set; } = new List<ListaElemek>();

    public virtual ICollection<Zeneszamok> Zeneszamok { get; set; } = new List<Zeneszamok>();
}
