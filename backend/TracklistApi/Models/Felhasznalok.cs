using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class Felhasznalok
{
    public uint Id { get; set; }

    public string Felhasznalonev { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string JelszoHash { get; set; } = null!;

    public string? Bemutatkozas { get; set; }

    public string? ProfilkepUrl { get; set; }

    public string Szerepkor { get; set; } = null!;

    public DateTime? TiltvaEddig { get; set; }

    public DateTime Letrehozva { get; set; }

    public DateTime? UtolsoBelepes { get; set; }

    public virtual ICollection<Bejegyzesek> Bejegyzesek { get; set; } = new List<Bejegyzesek>();

    public virtual ICollection<Bejelentesek> BejelentesekBejelentettFelh { get; set; } = new List<Bejelentesek>();

    public virtual ICollection<Bejelentesek> BejelentesekBejelento { get; set; } = new List<Bejelentesek>();

    public virtual ICollection<Bejelentesek> BejelentesekKezelo { get; set; } = new List<Bejelentesek>();

    public virtual ICollection<EloadoKovetesek> EloadoKovetesek { get; set; } = new List<EloadoKovetesek>();

    public virtual ICollection<Ertekelesek> Ertekelesek { get; set; } = new List<Ertekelesek>();

    public virtual ICollection<Hozzaszolasok> Hozzaszolasok { get; set; } = new List<Hozzaszolasok>();

    public virtual ICollection<Kedvelesek> Kedvelesek { get; set; } = new List<Kedvelesek>();

    public virtual ICollection<KedvencAlbumok> KedvencAlbumok { get; set; } = new List<KedvencAlbumok>();

    public virtual ICollection<Kovetesek> KovetesekKovetett { get; set; } = new List<Kovetesek>();

    public virtual ICollection<Kovetesek> KovetesekKoveto { get; set; } = new List<Kovetesek>();

    public virtual ICollection<Listak> Listak { get; set; } = new List<Listak>();

    public virtual ICollection<ZeneszamErtekelesek> ZeneszamErtekelesek { get; set; } = new List<ZeneszamErtekelesek>();
}
