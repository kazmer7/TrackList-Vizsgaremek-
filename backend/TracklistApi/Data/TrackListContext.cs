using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TracklistApi.Models;

namespace TracklistApi.Data;

public partial class TrackListContext : DbContext
{
    public TrackListContext(DbContextOptions<TrackListContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Album> Albums { get; set; }

    public virtual DbSet<AlbumArtist> AlbumArtists { get; set; }

    public virtual DbSet<AlbumGenre> AlbumGenres { get; set; }

    public virtual DbSet<AlbumStat> AlbumStats { get; set; }

    public virtual DbSet<Artist> Artists { get; set; }

    public virtual DbSet<ArtistFollow> ArtistFollows { get; set; }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<FavoriteAlbum> FavoriteAlbums { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<ListItem> ListItems { get; set; }

    public virtual DbSet<Post> Posts { get; set; }

    public virtual DbSet<PostLike> PostLikes { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Track> Tracks { get; set; }

    public virtual DbSet<TrackRating> TrackRatings { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserFollow> UserFollows { get; set; }

    public virtual DbSet<UserList> UserLists { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("albums");

            entity.HasIndex(e => new { e.Title, e.ArtistCredit }, "ft_albums_title");

            entity.HasIndex(e => e.ReleaseYear, "idx_albums_release_year");

            entity.HasIndex(e => e.Mbid, "uq_albums_mbid").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.ArtistCredit)
                .HasMaxLength(500)
                .HasColumnName("artist_credit");
            entity.Property(e => e.CoverUrl)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("cover_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.FirstReleaseDate)
                .HasMaxLength(10)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("first_release_date");
            entity.Property(e => e.MbUpdatedAt)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("mb_updated_at");
            entity.Property(e => e.Mbid).HasColumnName("mbid");
            entity.Property(e => e.ReleaseMbid)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("release_mbid");
            entity.Property(e => e.ReleaseYear)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("smallint(5) unsigned")
                .HasColumnName("release_year");
            entity.Property(e => e.Title)
                .HasMaxLength(500)
                .HasColumnName("title");
            entity.Property(e => e.Type)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("enum('album','single','ep','broadcast','other')")
                .HasColumnName("type");
        });

        modelBuilder.Entity<AlbumArtist>(entity =>
        {
            entity.HasKey(e => new { e.AlbumId, e.Position }).HasName("PRIMARY");

            entity.ToTable("album_artists");

            entity.HasIndex(e => e.ArtistId, "idx_album_artists_artist");

            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.Position)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("position");
            entity.Property(e => e.ArtistId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("artist_id");
            entity.Property(e => e.CreditedName)
                .HasMaxLength(255)
                .HasColumnName("credited_name");
            entity.Property(e => e.JoinPhrase)
                .HasMaxLength(50)
                .HasDefaultValueSql("''''''")
                .HasColumnName("join_phrase");

            entity.HasOne(d => d.Album).WithMany(p => p.AlbumArtists)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_album_artists_album");

            entity.HasOne(d => d.Artist).WithMany(p => p.AlbumArtists)
                .HasForeignKey(d => d.ArtistId)
                .HasConstraintName("fk_album_artists_artist");
        });

        modelBuilder.Entity<AlbumGenre>(entity =>
        {
            entity.HasKey(e => new { e.AlbumId, e.GenreId }).HasName("PRIMARY");

            entity.ToTable("album_genres");

            entity.HasIndex(e => e.GenreId, "idx_album_genres_genre");

            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.GenreId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("genre_id");
            entity.Property(e => e.VoteCount)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("vote_count");

            entity.HasOne(d => d.Album).WithMany(p => p.AlbumGenres)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_album_genres_album");

            entity.HasOne(d => d.Genre).WithMany(p => p.AlbumGenres)
                .HasForeignKey(d => d.GenreId)
                .HasConstraintName("fk_album_genres_genre");
        });

        modelBuilder.Entity<AlbumStat>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("album_stats");

            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.AverageRating)
                .HasPrecision(6)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("average_rating");
            entity.Property(e => e.ReviewCount)
                .HasColumnType("bigint(21)")
                .HasColumnName("review_count");
            entity.Property(e => e.WrittenReviewCount)
                .HasPrecision(23)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("written_review_count");
        });

        modelBuilder.Entity<Artist>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("artists");

            entity.HasIndex(e => e.Name, "idx_artists_name");

            entity.HasIndex(e => e.Mbid, "uq_artists_mbid").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.Country)
                .HasMaxLength(2)
                .HasDefaultValueSql("'NULL'")
                .IsFixedLength()
                .HasColumnName("country");
            entity.Property(e => e.Description)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Disambiguation)
                .HasMaxLength(255)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("disambiguation");
            entity.Property(e => e.MbUpdatedAt)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("mb_updated_at");
            entity.Property(e => e.Mbid).HasColumnName("mbid");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.SortName)
                .HasMaxLength(255)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("sort_name");
            entity.Property(e => e.Type)
                .HasMaxLength(30)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("type");
        });

        modelBuilder.Entity<ArtistFollow>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ArtistId }).HasName("PRIMARY");

            entity.ToTable("artist_follows");

            entity.HasIndex(e => e.ArtistId, "idx_artist_follows_artist");

            entity.Property(e => e.UserId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("user_id");
            entity.Property(e => e.ArtistId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("artist_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Artist).WithMany(p => p.ArtistFollows)
                .HasForeignKey(d => d.ArtistId)
                .HasConstraintName("fk_artist_follows_artist");

            entity.HasOne(d => d.User).WithMany(p => p.ArtistFollows)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_artist_follows_user");
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("comments");

            entity.HasIndex(e => new { e.PostId, e.CreatedAt }, "idx_comments_post");

            entity.HasIndex(e => e.UserId, "idx_comments_user");

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.Body)
                .HasMaxLength(2000)
                .HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsHidden).HasColumnName("is_hidden");
            entity.Property(e => e.PostId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("post_id");
            entity.Property(e => e.UserId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("user_id");

            entity.HasOne(d => d.Post).WithMany(p => p.Comments)
                .HasForeignKey(d => d.PostId)
                .HasConstraintName("fk_comments_post");

            entity.HasOne(d => d.User).WithMany(p => p.Comments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_comments_user");
        });

        modelBuilder.Entity<FavoriteAlbum>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.AlbumId }).HasName("PRIMARY");

            entity.ToTable("favorite_albums");

            entity.HasIndex(e => e.AlbumId, "idx_favorite_albums_album");

            entity.Property(e => e.UserId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("user_id");
            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("added_at");
            entity.Property(e => e.Position)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("position");

            entity.HasOne(d => d.Album).WithMany(p => p.FavoriteAlbums)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_favorite_albums_album");

            entity.HasOne(d => d.User).WithMany(p => p.FavoriteAlbums)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_favorite_albums_user");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("genres");

            entity.HasIndex(e => e.Mbid, "uq_genres_mbid").IsUnique();

            entity.HasIndex(e => e.Name, "uq_genres_name").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.Mbid)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("mbid");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<ListItem>(entity =>
        {
            entity.HasKey(e => new { e.ListId, e.AlbumId }).HasName("PRIMARY");

            entity.ToTable("list_items");

            entity.HasIndex(e => e.AlbumId, "idx_list_items_album");

            entity.HasIndex(e => new { e.ListId, e.Position }, "idx_list_items_order");

            entity.Property(e => e.ListId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("list_id");
            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("added_at");
            entity.Property(e => e.Note)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("note");
            entity.Property(e => e.Position)
                .HasColumnType("smallint(5) unsigned")
                .HasColumnName("position");

            entity.HasOne(d => d.Album).WithMany(p => p.ListItems)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_list_items_album");

            entity.HasOne(d => d.List).WithMany(p => p.ListItems)
                .HasForeignKey(d => d.ListId)
                .HasConstraintName("fk_list_items_list");
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("posts");

            entity.HasIndex(e => e.AlbumId, "fk_posts_album");

            entity.HasIndex(e => e.ListId, "fk_posts_list");

            entity.HasIndex(e => e.ReviewId, "fk_posts_review");

            entity.HasIndex(e => e.CreatedAt, "idx_posts_created");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "idx_posts_user");

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.AlbumId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.Body)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsHidden).HasColumnName("is_hidden");
            entity.Property(e => e.ListId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("list_id");
            entity.Property(e => e.ReviewId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("review_id");
            entity.Property(e => e.Type)
                .HasDefaultValueSql("'''post'''")
                .HasColumnType("enum('post','review','list')")
                .HasColumnName("type");
            entity.Property(e => e.UserId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("user_id");

            entity.HasOne(d => d.Album).WithMany(p => p.Posts)
                .HasForeignKey(d => d.AlbumId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_posts_album");

            entity.HasOne(d => d.List).WithMany(p => p.Posts)
                .HasForeignKey(d => d.ListId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_posts_list");

            entity.HasOne(d => d.Review).WithMany(p => p.Posts)
                .HasForeignKey(d => d.ReviewId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_posts_review");

            entity.HasOne(d => d.User).WithMany(p => p.Posts)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_posts_user");
        });

        modelBuilder.Entity<PostLike>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.PostId }).HasName("PRIMARY");

            entity.ToTable("post_likes");

            entity.HasIndex(e => e.PostId, "idx_post_likes_post");

            entity.Property(e => e.UserId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("user_id");
            entity.Property(e => e.PostId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("post_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Post).WithMany(p => p.PostLikes)
                .HasForeignKey(d => d.PostId)
                .HasConstraintName("fk_post_likes_post");

            entity.HasOne(d => d.User).WithMany(p => p.PostLikes)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_post_likes_user");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("reports");

            entity.HasIndex(e => e.CommentId, "fk_reports_comment");

            entity.HasIndex(e => e.HandledById, "fk_reports_handled_by");

            entity.HasIndex(e => e.PostId, "fk_reports_post");

            entity.HasIndex(e => e.ReportedUserId, "fk_reports_reported_user");

            entity.HasIndex(e => e.ReporterId, "fk_reports_reporter");

            entity.HasIndex(e => e.ReviewId, "fk_reports_review");

            entity.HasIndex(e => new { e.Status, e.CreatedAt }, "idx_reports_status");

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.CommentId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("comment_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.HandledAt)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("handled_at");
            entity.Property(e => e.HandledById)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("handled_by_id");
            entity.Property(e => e.PostId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("post_id");
            entity.Property(e => e.Reason)
                .HasMaxLength(500)
                .HasColumnName("reason");
            entity.Property(e => e.ReportedUserId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("reported_user_id");
            entity.Property(e => e.ReporterId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("reporter_id");
            entity.Property(e => e.ReviewId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("review_id");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'''open'''")
                .HasColumnType("enum('open','accepted','rejected')")
                .HasColumnName("status");
            entity.Property(e => e.Type)
                .HasColumnType("enum('review','post','comment','user')")
                .HasColumnName("type");

            entity.HasOne(d => d.Comment).WithMany(p => p.Reports)
                .HasForeignKey(d => d.CommentId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_reports_comment");

            entity.HasOne(d => d.HandledBy).WithMany(p => p.ReportHandledBies)
                .HasForeignKey(d => d.HandledById)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reports_handled_by");

            entity.HasOne(d => d.Post).WithMany(p => p.Reports)
                .HasForeignKey(d => d.PostId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_reports_post");

            entity.HasOne(d => d.ReportedUser).WithMany(p => p.ReportReportedUsers)
                .HasForeignKey(d => d.ReportedUserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_reports_reported_user");

            entity.HasOne(d => d.Reporter).WithMany(p => p.ReportReporters)
                .HasForeignKey(d => d.ReporterId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_reports_reporter");

            entity.HasOne(d => d.Review).WithMany(p => p.Reports)
                .HasForeignKey(d => d.ReviewId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_reports_review");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("reviews");

            entity.HasIndex(e => new { e.AlbumId, e.CreatedAt }, "idx_reviews_album");

            entity.HasIndex(e => new { e.UserId, e.AlbumId }, "uq_reviews_user_album").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.Body)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsHidden).HasColumnName("is_hidden");
            entity.Property(e => e.Rating)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("rating");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("user_id");

            entity.HasOne(d => d.Album).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_reviews_album");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_reviews_user");
        });

        modelBuilder.Entity<Track>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tracks");

            entity.HasIndex(e => e.Title, "ft_tracks_title");

            entity.HasIndex(e => e.RecordingMbid, "idx_tracks_recording");

            entity.HasIndex(e => new { e.AlbumId, e.DiscNumber, e.Position }, "uq_tracks_position").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.ArtistCredit)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("artist_credit");
            entity.Property(e => e.DiscNumber)
                .HasDefaultValueSql("'1'")
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("disc_number");
            entity.Property(e => e.LengthMs)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("length_ms");
            entity.Property(e => e.Position)
                .HasColumnType("smallint(5) unsigned")
                .HasColumnName("position");
            entity.Property(e => e.RecordingMbid).HasColumnName("recording_mbid");
            entity.Property(e => e.Title)
                .HasMaxLength(500)
                .HasColumnName("title");

            entity.HasOne(d => d.Album).WithMany(p => p.Tracks)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_tracks_album");
        });

        modelBuilder.Entity<TrackRating>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.TrackId }).HasName("PRIMARY");

            entity.ToTable("track_ratings");

            entity.HasIndex(e => e.TrackId, "idx_track_ratings_track");

            entity.Property(e => e.UserId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("user_id");
            entity.Property(e => e.TrackId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("track_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Rating)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("rating");

            entity.HasOne(d => d.Track).WithMany(p => p.TrackRatings)
                .HasForeignKey(d => d.TrackId)
                .HasConstraintName("fk_track_ratings_track");

            entity.HasOne(d => d.User).WithMany(p => p.TrackRatings)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_track_ratings_user");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "uq_users_email").IsUnique();

            entity.HasIndex(e => e.Username, "uq_users_username").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.BannedUntil)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("banned_until");
            entity.Property(e => e.Bio)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("bio");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.LastLoginAt)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("last_login_at");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.ProfilePictureUrl)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("profile_picture_url");
            entity.Property(e => e.Role)
                .HasDefaultValueSql("'''user'''")
                .HasColumnType("enum('user','moderator','admin')")
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(30)
                .HasColumnName("username");
        });

        modelBuilder.Entity<UserFollow>(entity =>
        {
            entity.HasKey(e => new { e.FollowerId, e.FollowedId }).HasName("PRIMARY");

            entity.ToTable("user_follows");

            entity.HasIndex(e => e.FollowedId, "idx_user_follows_followed");

            entity.Property(e => e.FollowerId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("follower_id");
            entity.Property(e => e.FollowedId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("followed_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Followed).WithMany(p => p.UserFollowFolloweds)
                .HasForeignKey(d => d.FollowedId)
                .HasConstraintName("fk_user_follows_followed");

            entity.HasOne(d => d.Follower).WithMany(p => p.UserFollowFollowers)
                .HasForeignKey(d => d.FollowerId)
                .HasConstraintName("fk_user_follows_follower");
        });

        modelBuilder.Entity<UserList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user_lists");

            entity.HasIndex(e => e.UserId, "idx_user_lists_user");

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.IsPublic)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_public");
            entity.Property(e => e.IsRanked).HasColumnName("is_ranked");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserLists)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_user_lists_user");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
