using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Post
{
    public uint Id { get; set; }

    public uint UserId { get; set; }

    public string Type { get; set; } = null!;

    public string? Body { get; set; }

    public uint? AlbumId { get; set; }

    public uint? ReviewId { get; set; }

    public uint? ListId { get; set; }

    public bool IsHidden { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Album? Album { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual UserList? List { get; set; }

    public virtual ICollection<PostLike> PostLikes { get; set; } = new List<PostLike>();

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    public virtual Review? Review { get; set; }

    public virtual User User { get; set; } = null!;
}
