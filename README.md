# Movies Microservices

CTIS 465 movie catalog. The [catalog](docs/er-diagram.md) follows the instructor's [Games example](https://github.com/cagilalsac/GamesMicroservices/tree/d9c6b9f6d008019680f63a527eab525d760b0621). Authentication and routing follow [Users](https://github.com/cagilalsac/UsersMicroservices/tree/8cfffbd144f769a49846375d36188bcfc197d426) and the [in-class project](https://github.com/cagilalsac/UsersMicroservicesCTIS/tree/e6b2fd6e3c65800b9691e28832e3376233a51234).

## Run locally

Use the .NET 8 SDK. From the repository root, build and set a local signing key once. Both APIs use the same development secret.

```sh
dotnet build MoviesMicroservices.sln
dotnet user-secrets set SecurityKey "$(openssl rand -hex 32)" --project Users.API
```

Alternatively, set the same random `SecurityKey` environment variable of at least 32 characters for both APIs. Start each service in a separate terminal or use its `http` profile in Rider.

```sh
dotnet run --project Users.API --launch-profile http
dotnet run --project Movies.API --launch-profile http
dotnet run --project Gateway.API --launch-profile http
```

Both APIs apply SQLite migrations on startup. Back up any old `MoviesDB.db` first. The Phase 1 migration keeps one genre per movie and removes the old join table. Users.API creates the instructor's demo accounts only in an empty `MovieUsers.db` in Development. These local accounts use the course example's plain-text passwords. Use only disposable data on localhost.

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

Use `/api/Movies`, `/api/Directors` and `/api/Genres` for lists, POST and PUT. Supply `id` in the PUT body. Append `/{id}` for a single GET or DELETE. Text filters match prefixes. Use `directorId` and `genreId` on the movie list to find related movies.
