# Movie Catalog ER diagram

Movie Catalog data model after the Phase 1 review. Each movie has one director and one genre.

```mermaid
erDiagram
    DIRECTOR ||--o{ MOVIE : directs
    GENRE ||--o{ MOVIE : classifies

    DIRECTOR {
        int Id PK
        string FirstName
        string LastName
        bool IsRetired
    }

    MOVIE {
        int Id PK
        string Name
        datetime ReleaseDate
        decimal TotalRevenue
        int DirectorId FK
        int GenreId FK
    }

    GENRE {
        int Id PK
        string Name
    }
```

Rules:

- Director (1) to Movie (N) through `Movie.DirectorId`.
- Genre (1) to Movie (N) through `Movie.GenreId`.
- A director or genre with movies cannot be deleted; the API returns 400 Bad Request and the database foreign keys enforce the same rule.
- Deleting a movie does not delete its director or genre.
- ReleaseDate is nullable.
