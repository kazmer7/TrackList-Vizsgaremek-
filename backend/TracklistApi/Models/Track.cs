using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Track
{
    public uint Id { get; set; }

    public uint AlbumId { get; set; }

    public Guid RecordingMbid { get; set; }

    public byte DiscNumber { get; set; }

    public ushort Position { get; set; }

    public string Title { get; set; } = null!;

    public string? ArtistCredit { get; set; }

    public uint? LengthMs { get; set; }

    public virtual Album Album { get; set; } = null!;

    public virtual ICollection<TrackRating> TrackRatings { get; set; } = new List<TrackRating>();
}
