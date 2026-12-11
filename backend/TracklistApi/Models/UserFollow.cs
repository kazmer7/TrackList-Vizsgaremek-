using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class UserFollow
{
    public uint FollowerId { get; set; }

    public uint FollowedId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User Followed { get; set; } = null!;

    public virtual User Follower { get; set; } = null!;
}
