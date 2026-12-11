using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Zeneszamok
{
    public uint Id { get; set; }

    public uint AlbumId { get; set; }

    public Guid RecordingMbid { get; set; }

    public byte Lemez { get; set; }

    public ushort Pozicio { get; set; }

    public string Cim { get; set; } = null!;

    public string? EloadoSzoveg { get; set; }

    public uint? HosszMs { get; set; }

    public virtual Albumok Album { get; set; } = null!;

    public virtual ICollection<ZeneszamErtekelesek> ZeneszamErtekelesek { get; set; } = new List<ZeneszamErtekelesek>();
}
