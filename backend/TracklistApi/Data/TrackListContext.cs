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

    public virtual DbSet<AlbumEloadok> AlbumEloadok { get; set; }

    public virtual DbSet<AlbumMufajok> AlbumMufajok { get; set; }

    public virtual DbSet<AlbumStatisztika> AlbumStatisztika { get; set; }

    public virtual DbSet<Albumok> Albumok { get; set; }

    public virtual DbSet<Bejegyzesek> Bejegyzesek { get; set; }

    public virtual DbSet<Bejelentesek> Bejelentesek { get; set; }

    public virtual DbSet<EloadoKovetesek> EloadoKovetesek { get; set; }

    public virtual DbSet<Eloadok> Eloadok { get; set; }

    public virtual DbSet<Ertekelesek> Ertekelesek { get; set; }

    public virtual DbSet<Felhasznalok> Felhasznalok { get; set; }

    public virtual DbSet<Hozzaszolasok> Hozzaszolasok { get; set; }

    public virtual DbSet<Kedvelesek> Kedvelesek { get; set; }

    public virtual DbSet<KedvencAlbumok> KedvencAlbumok { get; set; }

    public virtual DbSet<Kovetesek> Kovetesek { get; set; }

    public virtual DbSet<ListaElemek> ListaElemek { get; set; }

    public virtual DbSet<Listak> Listak { get; set; }

    public virtual DbSet<Mufajok> Mufajok { get; set; }

    public virtual DbSet<ZeneszamErtekelesek> ZeneszamErtekelesek { get; set; }

    public virtual DbSet<Zeneszamok> Zeneszamok { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AlbumEloadok>(entity =>
        {
            entity.HasKey(e => new { e.AlbumId, e.Pozicio }).HasName("PRIMARY");

            entity.ToTable("album_eloadok");

            entity.HasIndex(e => e.EloadoId, "idx_album_eloadok_eloado");

            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.Pozicio)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("pozicio");
            entity.Property(e => e.EloadoId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("eloado_id");
            entity.Property(e => e.Kreditnev)
                .HasMaxLength(255)
                .HasColumnName("kreditnev");
            entity.Property(e => e.Osszekoto)
                .HasMaxLength(50)
                .HasDefaultValueSql("''''''")
                .HasColumnName("osszekoto");

            entity.HasOne(d => d.Album).WithMany(p => p.AlbumEloadok)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_ae_album");

            entity.HasOne(d => d.Eloado).WithMany(p => p.AlbumEloadok)
                .HasForeignKey(d => d.EloadoId)
                .HasConstraintName("fk_ae_eloado");
        });

        modelBuilder.Entity<AlbumMufajok>(entity =>
        {
            entity.HasKey(e => new { e.AlbumId, e.MufajId }).HasName("PRIMARY");

            entity.ToTable("album_mufajok");

            entity.HasIndex(e => e.MufajId, "idx_album_mufajok_mufaj");

            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.MufajId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("mufaj_id");
            entity.Property(e => e.Szavazat)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("szavazat");

            entity.HasOne(d => d.Album).WithMany(p => p.AlbumMufajok)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_am_album");

            entity.HasOne(d => d.Mufaj).WithMany(p => p.AlbumMufajok)
                .HasForeignKey(d => d.MufajId)
                .HasConstraintName("fk_am_mufaj");
        });

        modelBuilder.Entity<AlbumStatisztika>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("album_statisztika");

            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.Atlag)
                .HasPrecision(6)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("atlag");
            entity.Property(e => e.ErtekelesekSzama)
                .HasColumnType("bigint(21)")
                .HasColumnName("ertekelesek_szama");
            entity.Property(e => e.VelemenyekSzama)
                .HasPrecision(23)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("velemenyek_szama");
        });

        modelBuilder.Entity<Albumok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("albumok");

            entity.HasIndex(e => new { e.Cim, e.EloadoSzoveg }, "ft_albumok_cim");

            entity.HasIndex(e => e.MegjelenesEve, "idx_albumok_ev");

            entity.HasIndex(e => e.Mbid, "uq_albumok_mbid").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.BoritoUrl)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("borito_url");
            entity.Property(e => e.Cim)
                .HasMaxLength(500)
                .HasColumnName("cim");
            entity.Property(e => e.EloadoSzoveg)
                .HasMaxLength(500)
                .HasColumnName("eloado_szoveg");
            entity.Property(e => e.ElsoMegjelenes)
                .HasMaxLength(10)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("elso_megjelenes");
            entity.Property(e => e.KiadasMbid)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("kiadas_mbid");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");
            entity.Property(e => e.MbFrissitve)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("mb_frissitve");
            entity.Property(e => e.Mbid).HasColumnName("mbid");
            entity.Property(e => e.MegjelenesEve)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("smallint(5) unsigned")
                .HasColumnName("megjelenes_eve");
            entity.Property(e => e.Tipus)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("enum('album','single','ep','broadcast','other')")
                .HasColumnName("tipus");
        });

        modelBuilder.Entity<Bejegyzesek>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("bejegyzesek");

            entity.HasIndex(e => e.AlbumId, "fk_bej_album");

            entity.HasIndex(e => e.ErtekelesId, "fk_bej_ert");

            entity.HasIndex(e => e.ListaId, "fk_bej_lista");

            entity.HasIndex(e => new { e.FelhasznaloId, e.Letrehozva }, "idx_bejegyzesek_felh");

            entity.HasIndex(e => e.Letrehozva, "idx_bejegyzesek_ido");

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.AlbumId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.ErtekelesId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("ertekeles_id");
            entity.Property(e => e.FelhasznaloId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("felhasznalo_id");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");
            entity.Property(e => e.ListaId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("lista_id");
            entity.Property(e => e.Rejtett).HasColumnName("rejtett");
            entity.Property(e => e.Szoveg)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("szoveg");
            entity.Property(e => e.Tipus)
                .HasDefaultValueSql("'''poszt'''")
                .HasColumnType("enum('poszt','ertekeles','lista')")
                .HasColumnName("tipus");

            entity.HasOne(d => d.Album).WithMany(p => p.Bejegyzesek)
                .HasForeignKey(d => d.AlbumId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_bej_album");

            entity.HasOne(d => d.Ertekeles).WithMany(p => p.Bejegyzesek)
                .HasForeignKey(d => d.ErtekelesId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_bej_ert");

            entity.HasOne(d => d.Felhasznalo).WithMany(p => p.Bejegyzesek)
                .HasForeignKey(d => d.FelhasznaloId)
                .HasConstraintName("fk_bej_felh");

            entity.HasOne(d => d.Lista).WithMany(p => p.Bejegyzesek)
                .HasForeignKey(d => d.ListaId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_bej_lista");
        });

        modelBuilder.Entity<Bejelentesek>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("bejelentesek");

            entity.HasIndex(e => e.BejegyzesId, "fk_bjl_bej");

            entity.HasIndex(e => e.BejelentoId, "fk_bjl_bejelento");

            entity.HasIndex(e => e.ErtekelesId, "fk_bjl_ert");

            entity.HasIndex(e => e.BejelentettFelhId, "fk_bjl_felh");

            entity.HasIndex(e => e.HozzaszolasId, "fk_bjl_hsz");

            entity.HasIndex(e => e.KezeloId, "fk_bjl_kezelo");

            entity.HasIndex(e => new { e.Allapot, e.Letrehozva }, "idx_bejelentesek_allapot");

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.Allapot)
                .HasDefaultValueSql("'''nyitott'''")
                .HasColumnType("enum('nyitott','elfogadva','elutasitva')")
                .HasColumnName("allapot");
            entity.Property(e => e.BejegyzesId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("bejegyzes_id");
            entity.Property(e => e.BejelentettFelhId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("bejelentett_felh_id");
            entity.Property(e => e.BejelentoId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("bejelento_id");
            entity.Property(e => e.ErtekelesId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("ertekeles_id");
            entity.Property(e => e.HozzaszolasId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("hozzaszolas_id");
            entity.Property(e => e.Indok)
                .HasMaxLength(500)
                .HasColumnName("indok");
            entity.Property(e => e.KezeloId)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("kezelo_id");
            entity.Property(e => e.Kezelve)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("kezelve");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");
            entity.Property(e => e.Tipus)
                .HasColumnType("enum('ertekeles','bejegyzes','hozzaszolas','felhasznalo')")
                .HasColumnName("tipus");

            entity.HasOne(d => d.Bejegyzes).WithMany(p => p.Bejelentesek)
                .HasForeignKey(d => d.BejegyzesId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_bjl_bej");

            entity.HasOne(d => d.BejelentettFelh).WithMany(p => p.BejelentesekBejelentettFelh)
                .HasForeignKey(d => d.BejelentettFelhId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_bjl_felh");

            entity.HasOne(d => d.Bejelento).WithMany(p => p.BejelentesekBejelento)
                .HasForeignKey(d => d.BejelentoId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_bjl_bejelento");

            entity.HasOne(d => d.Ertekeles).WithMany(p => p.Bejelentesek)
                .HasForeignKey(d => d.ErtekelesId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_bjl_ert");

            entity.HasOne(d => d.Hozzaszolas).WithMany(p => p.Bejelentesek)
                .HasForeignKey(d => d.HozzaszolasId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_bjl_hsz");

            entity.HasOne(d => d.Kezelo).WithMany(p => p.BejelentesekKezelo)
                .HasForeignKey(d => d.KezeloId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_bjl_kezelo");
        });

        modelBuilder.Entity<EloadoKovetesek>(entity =>
        {
            entity.HasKey(e => new { e.FelhasznaloId, e.EloadoId }).HasName("PRIMARY");

            entity.ToTable("eloado_kovetesek");

            entity.HasIndex(e => e.EloadoId, "idx_ekov_eloado");

            entity.Property(e => e.FelhasznaloId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("felhasznalo_id");
            entity.Property(e => e.EloadoId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("eloado_id");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");

            entity.HasOne(d => d.Eloado).WithMany(p => p.EloadoKovetesek)
                .HasForeignKey(d => d.EloadoId)
                .HasConstraintName("fk_ekov_eloado");

            entity.HasOne(d => d.Felhasznalo).WithMany(p => p.EloadoKovetesek)
                .HasForeignKey(d => d.FelhasznaloId)
                .HasConstraintName("fk_ekov_felh");
        });

        modelBuilder.Entity<Eloadok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("eloadok");

            entity.HasIndex(e => e.Nev, "idx_eloadok_nev");

            entity.HasIndex(e => e.Mbid, "uq_eloadok_mbid").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.Egyertelmusito)
                .HasMaxLength(255)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("egyertelmusito");
            entity.Property(e => e.Leiras)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("leiras");
            entity.Property(e => e.MbFrissitve)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("mb_frissitve");
            entity.Property(e => e.Mbid).HasColumnName("mbid");
            entity.Property(e => e.Nev).HasColumnName("nev");
            entity.Property(e => e.Orszag)
                .HasMaxLength(2)
                .HasDefaultValueSql("'NULL'")
                .IsFixedLength()
                .HasColumnName("orszag");
            entity.Property(e => e.RendezesiNev)
                .HasMaxLength(255)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("rendezesi_nev");
            entity.Property(e => e.Tipus)
                .HasMaxLength(30)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("tipus");
        });

        modelBuilder.Entity<Ertekelesek>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ertekelesek");

            entity.HasIndex(e => new { e.AlbumId, e.Letrehozva }, "idx_ertekelesek_album");

            entity.HasIndex(e => new { e.FelhasznaloId, e.AlbumId }, "uq_ertekelesek_fa").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.FelhasznaloId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("felhasznalo_id");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");
            entity.Property(e => e.Modositva)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("modositva");
            entity.Property(e => e.Pontszam)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("pontszam");
            entity.Property(e => e.Rejtett).HasColumnName("rejtett");
            entity.Property(e => e.Velemeny)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("velemeny");

            entity.HasOne(d => d.Album).WithMany(p => p.Ertekelesek)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_ert_album");

            entity.HasOne(d => d.Felhasznalo).WithMany(p => p.Ertekelesek)
                .HasForeignKey(d => d.FelhasznaloId)
                .HasConstraintName("fk_ert_felh");
        });

        modelBuilder.Entity<Felhasznalok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("felhasznalok");

            entity.HasIndex(e => e.Email, "uq_felhasznalok_email").IsUnique();

            entity.HasIndex(e => e.Felhasznalonev, "uq_felhasznalok_nev").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.Bemutatkozas)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("bemutatkozas");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Felhasznalonev)
                .HasMaxLength(30)
                .HasColumnName("felhasznalonev");
            entity.Property(e => e.JelszoHash)
                .HasMaxLength(255)
                .HasColumnName("jelszo_hash");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");
            entity.Property(e => e.ProfilkepUrl)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("profilkep_url");
            entity.Property(e => e.Szerepkor)
                .HasDefaultValueSql("'''felhasznalo'''")
                .HasColumnType("enum('felhasznalo','moderator','admin')")
                .HasColumnName("szerepkor");
            entity.Property(e => e.TiltvaEddig)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("tiltva_eddig");
            entity.Property(e => e.UtolsoBelepes)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("utolso_belepes");
        });

        modelBuilder.Entity<Hozzaszolasok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("hozzaszolasok");

            entity.HasIndex(e => new { e.BejegyzesId, e.Letrehozva }, "idx_hsz_bejegyzes");

            entity.HasIndex(e => e.FelhasznaloId, "idx_hsz_felh");

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.BejegyzesId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("bejegyzes_id");
            entity.Property(e => e.FelhasznaloId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("felhasznalo_id");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");
            entity.Property(e => e.Rejtett).HasColumnName("rejtett");
            entity.Property(e => e.Szoveg)
                .HasMaxLength(2000)
                .HasColumnName("szoveg");

            entity.HasOne(d => d.Bejegyzes).WithMany(p => p.Hozzaszolasok)
                .HasForeignKey(d => d.BejegyzesId)
                .HasConstraintName("fk_hsz_bej");

            entity.HasOne(d => d.Felhasznalo).WithMany(p => p.Hozzaszolasok)
                .HasForeignKey(d => d.FelhasznaloId)
                .HasConstraintName("fk_hsz_felh");
        });

        modelBuilder.Entity<Kedvelesek>(entity =>
        {
            entity.HasKey(e => new { e.FelhasznaloId, e.BejegyzesId }).HasName("PRIMARY");

            entity.ToTable("kedvelesek");

            entity.HasIndex(e => e.BejegyzesId, "idx_kedv_bej");

            entity.Property(e => e.FelhasznaloId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("felhasznalo_id");
            entity.Property(e => e.BejegyzesId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("bejegyzes_id");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");

            entity.HasOne(d => d.Bejegyzes).WithMany(p => p.Kedvelesek)
                .HasForeignKey(d => d.BejegyzesId)
                .HasConstraintName("fk_kedv_bej");

            entity.HasOne(d => d.Felhasznalo).WithMany(p => p.Kedvelesek)
                .HasForeignKey(d => d.FelhasznaloId)
                .HasConstraintName("fk_kedv_felh");
        });

        modelBuilder.Entity<KedvencAlbumok>(entity =>
        {
            entity.HasKey(e => new { e.FelhasznaloId, e.AlbumId }).HasName("PRIMARY");

            entity.ToTable("kedvenc_albumok");

            entity.HasIndex(e => e.AlbumId, "idx_kedvenc_album");

            entity.Property(e => e.FelhasznaloId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("felhasznalo_id");
            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.Hozzaadva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("hozzaadva");
            entity.Property(e => e.Pozicio)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("pozicio");

            entity.HasOne(d => d.Album).WithMany(p => p.KedvencAlbumok)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_ked_album");

            entity.HasOne(d => d.Felhasznalo).WithMany(p => p.KedvencAlbumok)
                .HasForeignKey(d => d.FelhasznaloId)
                .HasConstraintName("fk_ked_felh");
        });

        modelBuilder.Entity<Kovetesek>(entity =>
        {
            entity.HasKey(e => new { e.KovetoId, e.KovetettId }).HasName("PRIMARY");

            entity.ToTable("kovetesek");

            entity.HasIndex(e => e.KovetettId, "idx_kovetesek_kovetett");

            entity.Property(e => e.KovetoId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("koveto_id");
            entity.Property(e => e.KovetettId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("kovetett_id");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");

            entity.HasOne(d => d.Kovetett).WithMany(p => p.KovetesekKovetett)
                .HasForeignKey(d => d.KovetettId)
                .HasConstraintName("fk_kov_kovetett");

            entity.HasOne(d => d.Koveto).WithMany(p => p.KovetesekKoveto)
                .HasForeignKey(d => d.KovetoId)
                .HasConstraintName("fk_kov_koveto");
        });

        modelBuilder.Entity<ListaElemek>(entity =>
        {
            entity.HasKey(e => new { e.ListaId, e.AlbumId }).HasName("PRIMARY");

            entity.ToTable("lista_elemek");

            entity.HasIndex(e => e.AlbumId, "idx_lista_elemek_album");

            entity.HasIndex(e => new { e.ListaId, e.Pozicio }, "idx_lista_elemek_sorrend");

            entity.Property(e => e.ListaId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("lista_id");
            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.Hozzaadva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("hozzaadva");
            entity.Property(e => e.Megjegyzes)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("megjegyzes");
            entity.Property(e => e.Pozicio)
                .HasColumnType("smallint(5) unsigned")
                .HasColumnName("pozicio");

            entity.HasOne(d => d.Album).WithMany(p => p.ListaElemek)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_le_album");

            entity.HasOne(d => d.Lista).WithMany(p => p.ListaElemek)
                .HasForeignKey(d => d.ListaId)
                .HasConstraintName("fk_le_lista");
        });

        modelBuilder.Entity<Listak>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("listak");

            entity.HasIndex(e => e.FelhasznaloId, "idx_listak_felh");

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.Cim)
                .HasMaxLength(100)
                .HasColumnName("cim");
            entity.Property(e => e.FelhasznaloId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("felhasznalo_id");
            entity.Property(e => e.Leiras)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("text")
                .HasColumnName("leiras");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");
            entity.Property(e => e.Modositva)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("datetime")
                .HasColumnName("modositva");
            entity.Property(e => e.Publikus)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("publikus");
            entity.Property(e => e.Rangsorolt).HasColumnName("rangsorolt");

            entity.HasOne(d => d.Felhasznalo).WithMany(p => p.Listak)
                .HasForeignKey(d => d.FelhasznaloId)
                .HasConstraintName("fk_listak_felh");
        });

        modelBuilder.Entity<Mufajok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mufajok");

            entity.HasIndex(e => e.Mbid, "uq_mufajok_mbid").IsUnique();

            entity.HasIndex(e => e.Nev, "uq_mufajok_nev").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.Mbid)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("mbid");
            entity.Property(e => e.Nev)
                .HasMaxLength(100)
                .HasColumnName("nev");
        });

        modelBuilder.Entity<ZeneszamErtekelesek>(entity =>
        {
            entity.HasKey(e => new { e.FelhasznaloId, e.ZeneszamId }).HasName("PRIMARY");

            entity.ToTable("zeneszam_ertekelesek");

            entity.HasIndex(e => e.ZeneszamId, "idx_zert_zeneszam");

            entity.Property(e => e.FelhasznaloId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("felhasznalo_id");
            entity.Property(e => e.ZeneszamId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("zeneszam_id");
            entity.Property(e => e.Letrehozva)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime")
                .HasColumnName("letrehozva");
            entity.Property(e => e.Pontszam)
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("pontszam");

            entity.HasOne(d => d.Felhasznalo).WithMany(p => p.ZeneszamErtekelesek)
                .HasForeignKey(d => d.FelhasznaloId)
                .HasConstraintName("fk_zert_felh");

            entity.HasOne(d => d.Zeneszam).WithMany(p => p.ZeneszamErtekelesek)
                .HasForeignKey(d => d.ZeneszamId)
                .HasConstraintName("fk_zert_zsz");
        });

        modelBuilder.Entity<Zeneszamok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("zeneszamok");

            entity.HasIndex(e => e.Cim, "ft_zeneszamok_cim");

            entity.HasIndex(e => e.RecordingMbid, "idx_zeneszamok_recording");

            entity.HasIndex(e => new { e.AlbumId, e.Lemez, e.Pozicio }, "uq_zeneszamok_hely").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("id");
            entity.Property(e => e.AlbumId)
                .HasColumnType("int(10) unsigned")
                .HasColumnName("album_id");
            entity.Property(e => e.Cim)
                .HasMaxLength(500)
                .HasColumnName("cim");
            entity.Property(e => e.EloadoSzoveg)
                .HasMaxLength(500)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("eloado_szoveg");
            entity.Property(e => e.HosszMs)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10) unsigned")
                .HasColumnName("hossz_ms");
            entity.Property(e => e.Lemez)
                .HasDefaultValueSql("'1'")
                .HasColumnType("tinyint(3) unsigned")
                .HasColumnName("lemez");
            entity.Property(e => e.Pozicio)
                .HasColumnType("smallint(5) unsigned")
                .HasColumnName("pozicio");
            entity.Property(e => e.RecordingMbid).HasColumnName("recording_mbid");

            entity.HasOne(d => d.Album).WithMany(p => p.Zeneszamok)
                .HasForeignKey(d => d.AlbumId)
                .HasConstraintName("fk_zeneszamok_album");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
