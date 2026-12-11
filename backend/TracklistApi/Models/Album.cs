using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Album
{
    public uint Id { get; set; }

    public Guid Mbid { get; set; }

    public string Title { get; set; } = null!;

    public string ArtistCredit { get; set; } = null!;

    public string? Type { get; set; }

    public string? FirstReleaseDate { get; set; }

    public ushort? ReleaseYear { get; set; }

    public Guid? ReleaseMbid { get; set; }

    public string? CoverUrl { get; set; }

    public DateTime? MbUpdatedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AlbumArtist> AlbumArtists { get; set; } = new List<AlbumArtist>();

    public virtual ICollection<AlbumGenre> AlbumGenres { get; set; } = new List<AlbumGenre>();

    public virtual ICollection<FavoriteAlbum> FavoriteAlbums { get; set; } = new List<FavoriteAlbum>();

    public virtual ICollection<ListItem> ListItems { get; set; } = new List<ListItem>();

    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Track> Tracks { get; set; } = new List<Track>();
}
