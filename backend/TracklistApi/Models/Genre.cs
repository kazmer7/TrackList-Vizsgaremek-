using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Genre
{
    public uint Id { get; set; }

    public Guid? Mbid { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<AlbumGenre> AlbumGenres { get; set; } = new List<AlbumGenre>();
}
