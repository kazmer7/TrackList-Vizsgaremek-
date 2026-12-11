using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class User
{
    public uint Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Bio { get; set; }

    public string? ProfilePictureUrl { get; set; }

    public string Role { get; set; } = null!;

    public DateTime? BannedUntil { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public virtual ICollection<ArtistFollow> ArtistFollows { get; set; } = new List<ArtistFollow>();

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<FavoriteAlbum> FavoriteAlbums { get; set; } = new List<FavoriteAlbum>();

    public virtual ICollection<PostLike> PostLikes { get; set; } = new List<PostLike>();

    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    public virtual ICollection<Report> ReportHandledBies { get; set; } = new List<Report>();

    public virtual ICollection<Report> ReportReportedUsers { get; set; } = new List<Report>();

    public virtual ICollection<Report> ReportReporters { get; set; } = new List<Report>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<TrackRating> TrackRatings { get; set; } = new List<TrackRating>();

    public virtual ICollection<UserFollow> UserFollowFolloweds { get; set; } = new List<UserFollow>();

    public virtual ICollection<UserFollow> UserFollowFollowers { get; set; } = new List<UserFollow>();

    public virtual ICollection<UserList> UserLists { get; set; } = new List<UserList>();
}
