using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Comment
{
    public uint Id { get; set; }

    public uint PostId { get; set; }

    public uint UserId { get; set; }

    public string Body { get; set; } = null!;

    public bool IsHidden { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Post Post { get; set; } = null!;

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    public virtual User User { get; set; } = null!;
}
