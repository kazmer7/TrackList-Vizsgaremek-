using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Report
{
    public uint Id { get; set; }

    public uint? ReporterId { get; set; }

    public string Type { get; set; } = null!;

    public uint? ReviewId { get; set; }

    public uint? PostId { get; set; }

    public uint? CommentId { get; set; }

    public uint? ReportedUserId { get; set; }

    public string Reason { get; set; } = null!;

    public string Status { get; set; } = null!;

    public uint? HandledById { get; set; }

    public DateTime? HandledAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Comment? Comment { get; set; }

    public virtual User? HandledBy { get; set; }

    public virtual Post? Post { get; set; }

    public virtual User? ReportedUser { get; set; }

    public virtual User? Reporter { get; set; }

    public virtual Review? Review { get; set; }
}
