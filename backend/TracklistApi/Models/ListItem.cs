using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class ListItem
{
    public uint ListId { get; set; }

    public uint AlbumId { get; set; }

    public ushort Position { get; set; }

    public string? Note { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Album Album { get; set; } = null!;

    public virtual UserList List { get; set; } = null!;
}
