-- =====================================================================
-- TrackList – database schema (MySQL 8.0+ / MariaDB 11+)
-- Music data source: MusicBrainz API + Cover Art Archive
-- Records coming from MusicBrainz are identified by their MBID (36-char UUID);
-- our own tables use internal INT keys.
-- =====================================================================

DROP DATABASE IF EXISTS tracklist;
CREATE DATABASE tracklist
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;
USE tracklist;

-- ---------------------------------------------------------------------
-- 1. Users
-- ---------------------------------------------------------------------
CREATE TABLE users (
  id                   INT UNSIGNED NOT NULL AUTO_INCREMENT,
  username             VARCHAR(30)  NOT NULL,
  email                VARCHAR(255) NOT NULL,
  password_hash        VARCHAR(255) NOT NULL,      -- ASP.NET PasswordHasher output
  bio                  VARCHAR(500) NULL,
  profile_picture_url  VARCHAR(500) NULL,
  role                 ENUM('user','moderator','admin') NOT NULL DEFAULT 'user',
  banned_until         DATETIME     NULL,          -- NULL = not banned
  created_at           DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  last_login_at        DATETIME     NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_users_username (username),
  UNIQUE KEY uq_users_email    (email)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 2. MusicBrainz cache
-- ---------------------------------------------------------------------

-- MB "artist"
CREATE TABLE artists (
  id              INT UNSIGNED NOT NULL AUTO_INCREMENT,
  mbid            CHAR(36) CHARACTER SET ascii NOT NULL,
  name            VARCHAR(255) NOT NULL,
  sort_name       VARCHAR(255) NULL,               -- MB "sort-name", e.g. "Beatles, The"
  type            VARCHAR(30)  NULL,               -- MB "type": Person, Group, Orchestra, ...
  country         CHAR(2)      NULL,               -- MB "country" (ISO 3166-1)
  disambiguation  VARCHAR(255) NULL,               -- MB "disambiguation"
  description     TEXT         NULL,               -- our own bio, editable by admins
  mb_updated_at   DATETIME     NULL,               -- last time we fetched it from MB
  PRIMARY KEY (id),
  UNIQUE KEY uq_artists_mbid (mbid),
  KEY idx_artists_name (name)
) ENGINE=InnoDB;

-- MB "release group" = the album as a work (all of its releases in one group)
CREATE TABLE albums (
  id                  INT UNSIGNED NOT NULL AUTO_INCREMENT,
  mbid                CHAR(36) CHARACTER SET ascii NOT NULL,   -- release group MBID
  title               VARCHAR(500) NOT NULL,
  artist_credit       VARCHAR(500) NOT NULL,                   -- display credit, e.g. "Simon & Garfunkel"
  type                ENUM('album','single','ep','broadcast','other') NULL,  -- MB "primary-type"
  first_release_date  VARCHAR(10)  NULL,                       -- MB "first-release-date": "2012", "2012-05" or "2012-05-22"
  release_year        SMALLINT UNSIGNED NULL,                  -- extracted for filtering/sorting
  release_mbid        CHAR(36) CHARACTER SET ascii NULL,       -- the "release" the tracklist was taken from
  cover_url           VARCHAR(500) NULL,                       -- e.g. https://coverartarchive.org/release-group/{mbid}/front-500
  mb_updated_at       DATETIME     NULL,
  created_at          DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY uq_albums_mbid (mbid),
  KEY idx_albums_release_year (release_year),
  FULLTEXT KEY ft_albums_title (title, artist_credit)
) ENGINE=InnoDB;

-- MB "artist credit": an album can have several artists, with order and join phrases
CREATE TABLE album_artists (
  album_id       INT UNSIGNED NOT NULL,
  position       TINYINT UNSIGNED NOT NULL,        -- 0, 1, 2 ... within the credit
  artist_id      INT UNSIGNED NOT NULL,
  credited_name  VARCHAR(255) NOT NULL,            -- MB artist-credit "name" (may differ from the artist's name)
  join_phrase    VARCHAR(50)  NOT NULL DEFAULT '', -- MB "joinphrase", e.g. " & ", " feat. "
  PRIMARY KEY (album_id, position),
  KEY idx_album_artists_artist (artist_id),
  CONSTRAINT fk_album_artists_album  FOREIGN KEY (album_id)  REFERENCES albums(id)  ON DELETE CASCADE,
  CONSTRAINT fk_album_artists_artist FOREIGN KEY (artist_id) REFERENCES artists(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Tracklist of one selected release; MB "track" + its "recording"
CREATE TABLE tracks (
  id              INT UNSIGNED NOT NULL AUTO_INCREMENT,
  album_id        INT UNSIGNED NOT NULL,
  recording_mbid  CHAR(36) CHARACTER SET ascii NOT NULL,   -- recording MBID (shared across albums)
  disc_number     TINYINT UNSIGNED NOT NULL DEFAULT 1,     -- MB "medium" position
  position        SMALLINT UNSIGNED NOT NULL,              -- track number on the disc
  title           VARCHAR(500) NOT NULL,
  artist_credit   VARCHAR(500) NULL,                       -- only if it differs from the album's (e.g. feat.)
  length_ms       INT UNSIGNED NULL,                       -- MB "length" in milliseconds
  PRIMARY KEY (id),
  UNIQUE KEY uq_tracks_position (album_id, disc_number, position),
  KEY idx_tracks_recording (recording_mbid),
  FULLTEXT KEY ft_tracks_title (title),
  CONSTRAINT fk_tracks_album FOREIGN KEY (album_id) REFERENCES albums(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- MB genre (the official genre list; free-form tags are not stored)
CREATE TABLE genres (
  id    INT UNSIGNED NOT NULL AUTO_INCREMENT,
  mbid  CHAR(36) CHARACTER SET ascii NULL,
  name  VARCHAR(100) NOT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_genres_name (name),
  UNIQUE KEY uq_genres_mbid (mbid)
) ENGINE=InnoDB;

CREATE TABLE album_genres (
  album_id    INT UNSIGNED NOT NULL,
  genre_id    INT UNSIGNED NOT NULL,
  vote_count  INT UNSIGNED NOT NULL DEFAULT 0,     -- MB "count": how many MB editors tagged it
  PRIMARY KEY (album_id, genre_id),
  KEY idx_album_genres_genre (genre_id),
  CONSTRAINT fk_album_genres_album FOREIGN KEY (album_id) REFERENCES albums(id) ON DELETE CASCADE,
  CONSTRAINT fk_album_genres_genre FOREIGN KEY (genre_id) REFERENCES genres(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 3. Reviews, lists, favorites
-- ---------------------------------------------------------------------

-- Album rating + optional written review (one per user per album)
CREATE TABLE reviews (
  id          INT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id     INT UNSIGNED NOT NULL,
  album_id    INT UNSIGNED NOT NULL,
  rating      TINYINT UNSIGNED NOT NULL,           -- 1–5
  body        TEXT NULL,                           -- NULL = rating only
  is_hidden   BOOLEAN NOT NULL DEFAULT FALSE,      -- hidden by a moderator
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at  DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY uq_reviews_user_album (user_id, album_id),
  KEY idx_reviews_album (album_id, created_at),
  CONSTRAINT ck_reviews_rating CHECK (rating BETWEEN 1 AND 5),
  CONSTRAINT fk_reviews_user  FOREIGN KEY (user_id)  REFERENCES users(id)  ON DELETE CASCADE,
  CONSTRAINT fk_reviews_album FOREIGN KEY (album_id) REFERENCES albums(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Per-track rating (no text)
CREATE TABLE track_ratings (
  user_id     INT UNSIGNED NOT NULL,
  track_id    INT UNSIGNED NOT NULL,
  rating      TINYINT UNSIGNED NOT NULL,
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (user_id, track_id),
  KEY idx_track_ratings_track (track_id),
  CONSTRAINT ck_track_ratings_rating CHECK (rating BETWEEN 1 AND 5),
  CONSTRAINT fk_track_ratings_user  FOREIGN KEY (user_id)  REFERENCES users(id)  ON DELETE CASCADE,
  CONSTRAINT fk_track_ratings_track FOREIGN KEY (track_id) REFERENCES tracks(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- User-made album lists (named user_lists so the C# entity isn't called "List")
CREATE TABLE user_lists (
  id           INT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id      INT UNSIGNED NOT NULL,
  title        VARCHAR(100) NOT NULL,
  description  TEXT NULL,
  is_public    BOOLEAN NOT NULL DEFAULT TRUE,
  is_ranked    BOOLEAN NOT NULL DEFAULT FALSE,     -- numbered top list or not
  created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at   DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY idx_user_lists_user (user_id),
  CONSTRAINT fk_user_lists_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE list_items (
  list_id   INT UNSIGNED NOT NULL,
  album_id  INT UNSIGNED NOT NULL,
  position  SMALLINT UNSIGNED NOT NULL,
  note      VARCHAR(500) NULL,
  added_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (list_id, album_id),                -- an album can appear on a list only once
  KEY idx_list_items_order (list_id, position),
  KEY idx_list_items_album (album_id),
  CONSTRAINT fk_list_items_list  FOREIGN KEY (list_id)  REFERENCES user_lists(id) ON DELETE CASCADE,
  CONSTRAINT fk_list_items_album FOREIGN KEY (album_id) REFERENCES albums(id)     ON DELETE CASCADE
) ENGINE=InnoDB;

-- "Favorite albums" block on the profile
CREATE TABLE favorite_albums (
  user_id   INT UNSIGNED NOT NULL,
  album_id  INT UNSIGNED NOT NULL,
  position  TINYINT UNSIGNED NOT NULL DEFAULT 0,
  added_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (user_id, album_id),
  KEY idx_favorite_albums_album (album_id),
  CONSTRAINT fk_favorite_albums_user  FOREIGN KEY (user_id)  REFERENCES users(id)  ON DELETE CASCADE,
  CONSTRAINT fk_favorite_albums_album FOREIGN KEY (album_id) REFERENCES albums(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 4. Community: follows, feed, comments, likes
-- ---------------------------------------------------------------------

-- User follows user (self-follow is blocked by the backend, see the design doc)
CREATE TABLE user_follows (
  follower_id  INT UNSIGNED NOT NULL,
  followed_id  INT UNSIGNED NOT NULL,
  created_at   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (follower_id, followed_id),
  KEY idx_user_follows_followed (followed_id),
  CONSTRAINT fk_user_follows_follower FOREIGN KEY (follower_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_user_follows_followed FOREIGN KEY (followed_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- User follows artist ("Follow" button on the artist page)
CREATE TABLE artist_follows (
  user_id     INT UNSIGNED NOT NULL,
  artist_id   INT UNSIGNED NOT NULL,
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (user_id, artist_id),
  KEY idx_artist_follows_artist (artist_id),
  CONSTRAINT fk_artist_follows_user   FOREIGN KEY (user_id)   REFERENCES users(id)   ON DELETE CASCADE,
  CONSTRAINT fk_artist_follows_artist FOREIGN KEY (artist_id) REFERENCES artists(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Feed post. Either a plain post, or a shared review / new list.
CREATE TABLE posts (
  id          INT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id     INT UNSIGNED NOT NULL,
  type        ENUM('post','review','list') NOT NULL DEFAULT 'post',
  body        TEXT NULL,
  album_id    INT UNSIGNED NULL,                   -- album attached to a post (optional)
  review_id   INT UNSIGNED NULL,                   -- when type = 'review'
  list_id     INT UNSIGNED NULL,                   -- when type = 'list'
  is_hidden   BOOLEAN NOT NULL DEFAULT FALSE,
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY idx_posts_created (created_at),
  KEY idx_posts_user (user_id, created_at),
  CONSTRAINT fk_posts_user   FOREIGN KEY (user_id)   REFERENCES users(id)      ON DELETE CASCADE,
  CONSTRAINT fk_posts_album  FOREIGN KEY (album_id)  REFERENCES albums(id)     ON DELETE SET NULL,
  CONSTRAINT fk_posts_review FOREIGN KEY (review_id) REFERENCES reviews(id)    ON DELETE CASCADE,
  CONSTRAINT fk_posts_list   FOREIGN KEY (list_id)   REFERENCES user_lists(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE comments (
  id          INT UNSIGNED NOT NULL AUTO_INCREMENT,
  post_id     INT UNSIGNED NOT NULL,
  user_id     INT UNSIGNED NOT NULL,
  body        VARCHAR(2000) NOT NULL,
  is_hidden   BOOLEAN NOT NULL DEFAULT FALSE,
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY idx_comments_post (post_id, created_at),
  KEY idx_comments_user (user_id),
  CONSTRAINT fk_comments_post FOREIGN KEY (post_id) REFERENCES posts(id) ON DELETE CASCADE,
  CONSTRAINT fk_comments_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE post_likes (
  user_id     INT UNSIGNED NOT NULL,
  post_id     INT UNSIGNED NOT NULL,
  created_at  DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (user_id, post_id),
  KEY idx_post_likes_post (post_id),
  CONSTRAINT fk_post_likes_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
  CONSTRAINT fk_post_likes_post FOREIGN KEY (post_id) REFERENCES posts(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 5. Moderation (handled by the WPF admin app)
-- ---------------------------------------------------------------------
-- Exactly one target column is filled, depending on type; the backend enforces this
-- (MySQL does not allow a CHECK on a column that has an ON DELETE action).
CREATE TABLE reports (
  id                INT UNSIGNED NOT NULL AUTO_INCREMENT,
  reporter_id       INT UNSIGNED NULL,
  type              ENUM('review','post','comment','user') NOT NULL,
  review_id         INT UNSIGNED NULL,
  post_id           INT UNSIGNED NULL,
  comment_id        INT UNSIGNED NULL,
  reported_user_id  INT UNSIGNED NULL,
  reason            VARCHAR(500) NOT NULL,
  status            ENUM('open','accepted','rejected') NOT NULL DEFAULT 'open',
  handled_by_id     INT UNSIGNED NULL,             -- the admin/moderator who closed it
  handled_at        DATETIME NULL,
  created_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY idx_reports_status (status, created_at),
  CONSTRAINT fk_reports_reporter      FOREIGN KEY (reporter_id)      REFERENCES users(id)    ON DELETE SET NULL,
  CONSTRAINT fk_reports_review        FOREIGN KEY (review_id)        REFERENCES reviews(id)  ON DELETE CASCADE,
  CONSTRAINT fk_reports_post          FOREIGN KEY (post_id)          REFERENCES posts(id)    ON DELETE CASCADE,
  CONSTRAINT fk_reports_comment       FOREIGN KEY (comment_id)       REFERENCES comments(id) ON DELETE CASCADE,
  CONSTRAINT fk_reports_reported_user FOREIGN KEY (reported_user_id) REFERENCES users(id)    ON DELETE CASCADE,
  CONSTRAINT fk_reports_handled_by    FOREIGN KEY (handled_by_id)    REFERENCES users(id)    ON DELETE SET NULL
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- 6. View: album statistics (average, counts) – "Popular albums", album page
-- ---------------------------------------------------------------------
CREATE VIEW album_stats AS
SELECT a.id                        AS album_id,
       COUNT(r.id)                 AS review_count,
       ROUND(AVG(r.rating), 2)     AS average_rating,
       SUM(r.body IS NOT NULL)     AS written_review_count
FROM albums a
LEFT JOIN reviews r ON r.album_id = a.id AND r.is_hidden = FALSE
GROUP BY a.id;
