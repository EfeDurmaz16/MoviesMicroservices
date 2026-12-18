# Movies Microservices

CTIS 465 [movie catalog](docs/er-diagram.md), adapted from the instructor's [UsersMicroservices](https://github.com/cagilalsac/UsersMicroservices/tree/8cfffbd144f769a49846375d36188bcfc197d426). The catalog controllers follow `StatusesController`. Movie commands follow `User`, genre names follow `Role`, and both parent delete handlers follow `StatusRemove`.

## Run locally

Open `MoviesMicroservices.sln` in Rider with the .NET 8 SDK. Run the `http` profiles for Users.API, Movies.API and Gateway.API. No key setup is needed for the local demo. Alternatively, run these commands from the repository root in separate terminals.

```sh
dotnet run --project Users.API --launch-profile http
dotnet run --project Movies.API --launch-profile http
dotnet run --project Gateway.API --launch-profile http
```

Both APIs apply SQLite migrations on startup. Back up any old `MoviesDB.db` first. The Phase 1 migration keeps one genre per movie and removes the old join table.

This project is for local coursework only. Both APIs default to the same public demo key in `Program.cs`, even under the Movies HTTPS profile. Anyone with that key can sign tokens. Use disposable data on localhost. Users.API creates the demo accounts in an empty `MovieUsers.db`.

## Try the services

1. Open [Users Swagger](http://localhost:5198/swagger). Send `POST /api/Token` with `{"userName":"admin","password":"admin"}`. Use `user` for both fields to try the User role.
2. Copy the entire `jwt` value, including `Bearer `, into **Authorize** in [Movies Swagger](http://localhost:5223/swagger).
3. As Admin, run `GET /api/SeedDb` once to populate an empty catalog. Open the [movie list through the gateway](http://localhost:5263/api/movies?name=Int&releaseYear=2014). An empty result returns 204.
4. For a new token, send the latest response with both `jwt` and `refreshToken` to `POST /api/RefreshToken`. Replace both values after each refresh.

The gateway at `http://localhost:5263` accepts the same API paths and forwards the Authorization header.

| Catalog request | Access |
| --- | --- |
| `GET /api/Movies` | Anonymous |
| Other catalog reads | Signed-in user |
| POST, PUT, DELETE and sample data | Admin |

Use `/api/Movies`, `/api/Directors` and `/api/Genres` for lists, POST and PUT. Supply `id` in the PUT body. Append `/{id}` for a single GET or DELETE. Text filters match case-insensitive substrings. Use `directorId` and `genreId` on the movie list to find related movies.
