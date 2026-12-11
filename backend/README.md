# TrackList backend (ASP.NET Core Web API)

## Helyi futtatás

A titkos beállítások (connection string, JWT kulcs) nincsenek a repóban, ezeket mindenkinek a saját gépén kell beállítania
`dotnet user-secrets`-szel. A `backend/TracklistApi` mappában:

```bash
dotnet user-secrets set "ConnectionStrings:TrackList" "Server=127.0.0.1;Port=3306;Database=tracklist;User=root;Password=;"
dotnet user-secrets set "Jwt:Key" "<legalább 32 karakteres véletlen szöveg>"
dotnet run
```

Fejlesztői módban az API dokumentáció és tesztfelület: `http://localhost:5194/scalar/v1`

## Adatbázis-modellek újragenerálása (database-first)

Ha változik az adatbázisséma:

```bash
dotnet tool restore
dotnet ef dbcontext scaffold "Name=ConnectionStrings:TrackList" MySql.EntityFrameworkCore --context TrackListContext --context-dir Data --output-dir Models --no-onconfiguring --force
```

## Végpontok

| Metódus | Útvonal | Leírás |
|---|---|---|
| POST | `/api/auth/register` | Regisztráció, tokent ad vissza |
| POST | `/api/auth/login` | Belépés felhasználónévvel vagy e-maillel (`usernameOrEmail`, `password`) |
| GET | `/api/auth/me` | A bejelentkezett felhasználó adatai (Bearer token kell) |
