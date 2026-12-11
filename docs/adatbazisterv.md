# TrackList – Adatbázisterv

MySQL 8.0+ / MariaDB 11+ (tesztelve: MySQL 8.4.13 és MariaDB 12.3.4). A futtatható létrehozó script: `db/tracklist_schema.sql`.

A tábla- és oszlopnevek angolok (snake_case), hogy a backend kódja is végig angol lehessen; a fő táblák (`users`, `albums`, `reviews`, `posts`, `user_lists`) a korábbi előkészítő dokumentáció magyar tábláinak felelnek meg, kibővítve a drótvázakon látható funkciókkal (követés, kedvelés, hozzászólás, kedvenc albumok, zeneszámok).

## 1. Hogyan jön be a zenei adat (MusicBrainz)

A MusicBrainz-ben három különböző szint van, és fontos, hogy melyiket nevezzük "albumnak":

| MusicBrainz fogalom | Mit jelent | Nálunk |
|---|---|---|
| **Release group** | Az album mint mű. Egy release group-ba tartozik minden kiadása (sima, deluxe, remaster, vinyl…). Minden release pontosan egy release group-ba tartozik. | `albums` – ezt értékelik a felhasználók |
| **Release** | Egy konkrét kiadás (dátum, ország, vonalkód, kiadó). | csak `albums.release_mbid`: innen vesszük a tracklistát |
| **Medium / Track / Recording** | Medium = egy lemez; Track = egy szám egy adott lemezen; Recording = maga a felvétel, ami több kiadáson is szerepelhet | `tracks` (lemez + pozíció + recording MBID) |
| **Artist credit** | Az előadó(k) kiírása: több előadó, mindegyikhez kiírt név és összekötő ("joinphrase", pl. `" & "`, `" feat. "`) | `album_artists` + `albums.artist_credit` |
| **Genre** | A tagek közül a hivatalos műfajlistán szereplők, saját MBID-val | `genres`, `album_genres` |

Miért release group az album? Ha release-t értékelnének, a "Nevermind" értékelései szétszóródnának tucatnyi kiadás között. RYM és AOTY is így működik.

**Folyamat:** a keresés élőben megy a MusicBrainz API-ra. Amikor egy felhasználó megnyit vagy értékel egy albumot, a backend lekéri (`/ws/2/release-group/{mbid}?inc=artist-credits+genres+releases&fmt=json`, majd egy kiválasztott release-t `inc=recordings`-szal), és elmenti a helyi táblákba. Onnantól a saját adatbázisból szolgáljuk ki, az `mb_updated_at` alapján pedig időnként frissítjük.

Amire a backendnél figyelni kell (a MusicBrainz API dokumentációja szerint):
- legfeljebb **1 kérés másodpercenként** IP-címenként, különben 503-at kapunk;
- kötelező az értelmes **User-Agent**, pl. `TrackList/0.1 ( kapcsolat-email )`;
- az MBID 36 karakteres UUID. Ha két MB entitást összevonnak, a régi MBID átirányít az újra, így ha a válaszban más `id` jön vissza, frissíteni kell a tárolt `mbid`-t;
- a `first-release-date` lehet csak év (`"1991"`) vagy év-hónap is, ezért szövegként tároljuk, és mellé kiemeljük az évet (`release_year`) szűréshez.

**Borító:** Cover Art Archive, `https://coverartarchive.org/release-group/{mbid}/front-500` (méretek: 250 / 500 / 1200). Ha nincs borító, 404-et ad, ezért `cover_url` csak akkor kap értéket, ha van kép.

## 2. ER-diagram

```mermaid
erDiagram
    users ||--o{ reviews : ir
    users ||--o{ track_ratings : pontoz
    users ||--o{ user_lists : keszit
    users ||--o{ favorite_albums : jelol
    users ||--o{ user_follows : "kovet (koveto)"
    users ||--o{ user_follows : "kovetik (kovetett)"
    users ||--o{ artist_follows : kovet
    users ||--o{ posts : posztol
    users ||--o{ comments : ir
    users ||--o{ post_likes : kedvel
    users ||--o{ reports : "bejelent / kezel"

    albums ||--|{ album_artists : "artist credit"
    artists ||--o{ album_artists : szerepel
    artists ||--o{ artist_follows : "kovetik"
    albums ||--o{ tracks : tartalmaz
    albums ||--o{ album_genres : besorolas
    genres ||--o{ album_genres : besorolas

    albums ||--o{ reviews : kap
    tracks ||--o{ track_ratings : kap
    user_lists ||--o{ list_items : tartalmaz
    albums ||--o{ list_items : szerepel
    albums ||--o{ favorite_albums : szerepel

    posts ||--o{ comments : kap
    posts ||--o{ post_likes : kap
    reviews |o--o{ posts : "megosztva"
    user_lists |o--o{ posts : "megosztva"
    albums |o--o{ posts : "csatolva"

    reviews |o--o{ reports : cel
    posts |o--o{ reports : cel
    comments |o--o{ reports : cel

    users {
        int id PK
        varchar username UK
        varchar email UK
        varchar password_hash
        enum role
        datetime banned_until
    }
    artists {
        int id PK
        char36 mbid UK
        varchar name
        varchar sort_name
        varchar type
    }
    albums {
        int id PK
        char36 mbid UK "release group"
        varchar title
        varchar artist_credit
        enum type
        varchar first_release_date
        smallint release_year
        char36 release_mbid "release"
        varchar cover_url
        datetime mb_updated_at
    }
    album_artists {
        int album_id PK,FK
        tinyint position PK
        int artist_id FK
        varchar credited_name
        varchar join_phrase
    }
    tracks {
        int id PK
        int album_id FK
        char36 recording_mbid
        tinyint disc_number
        smallint position
        varchar title
        int length_ms
    }
    genres {
        int id PK
        char36 mbid UK
        varchar name UK
    }
    album_genres {
        int album_id PK,FK
        int genre_id PK,FK
        int vote_count
    }
    reviews {
        int id PK
        int user_id FK
        int album_id FK
        tinyint rating "1-5"
        text body
        bool is_hidden
    }
    track_ratings {
        int user_id PK,FK
        int track_id PK,FK
        tinyint rating
    }
    user_lists {
        int id PK
        int user_id FK
        varchar title
        bool is_public
        bool is_ranked
    }
    list_items {
        int list_id PK,FK
        int album_id PK,FK
        smallint position
        varchar note
    }
    favorite_albums {
        int user_id PK,FK
        int album_id PK,FK
        tinyint position
    }
    user_follows {
        int follower_id PK,FK
        int followed_id PK,FK
    }
    artist_follows {
        int user_id PK,FK
        int artist_id PK,FK
    }
    posts {
        int id PK
        int user_id FK
        enum type
        text body
        int album_id FK
        int review_id FK
        int list_id FK
        bool is_hidden
    }
    comments {
        int id PK
        int post_id FK
        int user_id FK
        varchar body
        bool is_hidden
    }
    post_likes {
        int user_id PK,FK
        int post_id PK,FK
    }
    reports {
        int id PK
        int reporter_id FK
        enum type
        int review_id FK
        int post_id FK
        int comment_id FK
        int reported_user_id FK
        enum status
        int handled_by_id FK
    }
```

## 3. Táblák

Minden tábla InnoDB, `utf8mb4` (ékezetek, emojik, japán/koreai albumcímek miatt). Az MBID-k `CHAR(36) CHARACTER SET ascii` típusúak. Az idegen kulcsokhoz a MySQL automatikusan indexet tesz, ezeket külön nem soroljuk fel.

### Felhasználók

**users** – regisztrált felhasználók, adminok is.
| Oszlop | Típus | Megjegyzés |
|---|---|---|
| id | INT UNSIGNED, PK, AI | |
| username | VARCHAR(30), UNIQUE | |
| email | VARCHAR(255), UNIQUE | |
| password_hash | VARCHAR(255) | soha nem nyers jelszó |
| bio | VARCHAR(500) NULL | profil |
| profile_picture_url | VARCHAR(500) NULL | |
| role | ENUM('user','moderator','admin') | a WPF admin csak admin/moderator szerepkörrel léphet be |
| banned_until | DATETIME NULL | NULL = nincs tiltva; ideiglenes és végleges (messzi dátum) tiltásra is jó |
| created_at, last_login_at | DATETIME | |

### MusicBrainz cache

**artists** – MB artist. `mbid` UNIQUE, `name`, `sort_name` (sort-name), `type` (Person/Group…), `country` (ISO kód), `disambiguation` (disambiguation, pl. két azonos nevű zenekar megkülönböztetésére), `description` (saját, adminból szerkeszthető bemutatkozó), `mb_updated_at`. Index: `name`.

**albums** – MB release group. `mbid` UNIQUE, `title`, `artist_credit` (kész kiírás, hogy listázásnál ne kelljen joinolni), `type` (MB primary type: album/single/ep/broadcast/other), `first_release_date` (VARCHAR(10), lásd fent), `release_year`, `release_mbid`, `cover_url`, `mb_updated_at`. Indexek: `release_year`, FULLTEXT (`title`, `artist_credit`) a helyi kereséshez.

**album_artists** – az artist credit sorai. PK (`album_id`, `position`). `artist_id` FK, `credited_name` (ahogy az albumon szerepel), `join_phrase` (joinphrase). Ebből jön az előadó adatlapon az "Albumok / EP-k" lista.

**tracks** – a kiválasztott kiadás tracklistája. `album_id` FK, `recording_mbid`, `disc_number`, `position`, `title`, `artist_credit` (csak ha eltér, pl. feat.), `length_ms`. UNIQUE (`album_id`, `disc_number`, `position`). Index: `recording_mbid`, FULLTEXT `title`.

**genres** – `name` UNIQUE, `mbid` UNIQUE NULL. **album_genres** – kapcsolótábla, PK (`album_id`, `genre_id`), `vote_count` = MB "count", ebből választjuk ki a fő műfajt.

### Értékelés és listák

**reviews** – pontszám + opcionális vélemény egy táblában. UNIQUE (`user_id`, `album_id`): egy felhasználó egy albumot egyszer értékel, újraértékeléskor UPDATE. CHECK: `rating BETWEEN 1 AND 5`. `is_hidden` a moderációhoz. Index: (`album_id`, `created_at`) az adatlap véleménylistájához.

**track_ratings** – PK (`user_id`, `track_id`), `rating` 1–5.

**user_lists** – `user_id` FK, `title`, `description`, `is_public`, `is_ranked` (számozott toplista-e).

**list_items** – PK (`list_id`, `album_id`), `position`, `note`. Index (`list_id`, `position`) a rendezett listázáshoz.

**favorite_albums** – a profil "Kedvenc albumok" blokkja. PK (`user_id`, `album_id`), `position`.

### Közösség

**user_follows** – felhasználó követ felhasználót, PK (`follower_id`, `followed_id`). **artist_follows** – felhasználó követ előadót.

**posts** – a hírfolyam elemei. `type`: `post` (saját szöveg, opcionálisan csatolt albummal), `review` (egy értékelés megosztása, `review_id`), `list` (új lista, `list_id`). Indexek: `created_at`, (`user_id`, `created_at`) a "követettek friss posztjai" lekérdezéshez.

**comments** – `post_id`, `user_id`, `body`, `is_hidden`. **post_likes** – PK (`user_id`, `post_id`), így egy bejegyzést egyszer lehet kedvelni.

### Moderáció (WPF admin)

**reports** – `type` szerint pontosan egy cél-oszlop van kitöltve (`review_id` / `post_id` / `comment_id` / `reported_user_id`). `reason`, `status` (`open` / `accepted` / `rejected`), `handled_by_id` (admin), `handled_at`. Index (`status`, `created_at`) a "nyitott bejelentések" listához. Elfogadáskor az admin a cél `is_hidden` mezőjét állítja TRUE-ra, vagy kitiltja a felhasználót.

### Nézet

**album_stats** – albumonként értékelésszám, átlag, véleményszám (a rejtett értékeléseket kihagyja). Ebből megy az adatlap "Átlagos értékelés: 4,2 / 5 · 124 felhasználó" sora és a "Népszerű albumok".

## 4. Fontosabb döntések röviden

1. **Belső INT kulcs + egyedi MBID.** A saját táblák kis, gyors INT kulcsokkal hivatkoznak egymásra, az MBID csak a MusicBrainz-zel való összekötésre kell. Így egy MBID-változás (entitások összevonása) egyetlen mező frissítése.
2. **Csak azt tároljuk el, amit valaki megnyitott vagy értékelt.** A teljes MusicBrainz-adatbázis több millió release; nem cél lemásolni.
3. **Egy kiadás tracklistája.** Egy release group-on belül a kiadások tracklistája eltérhet (bónusz számok). Egyet választunk (pl. a legkorábbi hivatalos, `status = official` kiadást), és eltároljuk a `release_mbid`-t, hogy látsszon, honnan jön.
4. **Pontszám és vélemény egy táblában**, ahogy a korábbi tervben is szerepelt. Egyszerűbb lekérdezések, és a UNIQUE kulcs garantálja az "egy felhasználó, egy értékelés" szabályt. A drótvázak alapján 1–5 egész skála; ha RYM-szerű fél csillag kell, a `rating` lehet 1–10 (felcsillagokban), csak a CHECK változik.
5. **A hírfolyam egyetlen táblán megy (`posts`).** Értékelés vagy lista megosztásakor a backend létrehoz egy bejegyzést, így a kedvelés és a hozzászólás mindig csak bejegyzésre mutat, valódi idegen kulccsal (nem kell "polimorf" cél_tipus+cél_id megoldás).
6. **Műfajok:** csak a MusicBrainz hivatalos műfajlistáját tároljuk (`inc=genres`), a szabad tageket (`inc=tags`) nem, mert azok zajosak.
7. **Szerepkör ENUM-ként** a felhasználó táblában, mert csak három fix szerepkör van; külön szerepkör tábla ennél túlzás lenne.

**Amit a backendnek kell ellenőriznie** (a MySQL CHECK nem használható olyan oszlopon, amelyhez ON DELETE CASCADE / SET NULL tartozik): önmaga követésének tiltása (`follower_id <> followed_id`), és hogy a `reports` / `posts` sorában a `type`-nak megfelelő cél-oszlop legyen kitöltve.

**Törlés:** a felhasználó törlése kaszkádolva törli az értékeléseit, listáit, posztjait. Éles működésben érdemesebb tiltani (`banned_until`), mint törölni.

**Szándékosan kihagytuk** (később bővíthető): kiadások (release) és kiadók teljes tárolása, release group másodlagos típusok (live, compilation, soundtrack…), értesítések, admin műveleti napló.

## 5. Ellenőrzés

A scriptet MySQL 8.4.13-on és MariaDB 12.3.4-en lefuttattuk: minden tábla és a nézet létrejött. Mintaadatokkal teszteltük, hogy a CHECK elutasítja a 6-os pontszámot, a UNIQUE kulcs a második értékelést ugyanarra az albumra, és hogy egy felhasználó törlése kaszkádolva törli a hozzá tartozó értékeléseket, bejegyzéseket, hozzászólásokat és bejelentéseket.

## Források

- MusicBrainz – Release Group: https://musicbrainz.org/doc/Release_Group
- MusicBrainz – Release: https://musicbrainz.org/doc/Release
- MusicBrainz – Recording / Track: https://musicbrainz.org/doc/Recording, https://musicbrainz.org/doc/Track
- MusicBrainz API (rate limit, User-Agent, inc paraméterek, típusok): https://musicbrainz.org/doc/MusicBrainz_API
- MusicBrainz Identifier: https://musicbrainz.org/doc/MusicBrainz_Identifier
- Cover Art Archive API: https://musicbrainz.org/doc/Cover_Art_Archive/API
- MySQL 8.4 – CHECK constraints: https://dev.mysql.com/doc/refman/8.4/en/create-table-check-constraints.html
