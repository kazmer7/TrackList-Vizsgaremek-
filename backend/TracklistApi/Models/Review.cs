using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Review
{
    public uint Id { get; set; }

    public uint UserId { get; set; }

    public uint AlbumId { get; set; }

    public byte Rating { get; set; }

    public string? Body { get; set; }

    public bool IsHidden { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Album Album { get; set; } = null!;

    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    public virtual User User { get; set; } = null!;
}
