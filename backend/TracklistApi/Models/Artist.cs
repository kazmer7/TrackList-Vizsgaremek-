using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Artist
{
    public uint Id { get; set; }

    public Guid Mbid { get; set; }

    public string Name { get; set; } = null!;

    public string? SortName { get; set; }

    public string? Type { get; set; }

    public string? Country { get; set; }

    public string? Disambiguation { get; set; }

    public string? Description { get; set; }

    public DateTime? MbUpdatedAt { get; set; }

    public virtual ICollection<AlbumArtist> AlbumArtists { get; set; } = new List<AlbumArtist>();

    public virtual ICollection<ArtistFollow> ArtistFollows { get; set; } = new List<ArtistFollow>();
}
