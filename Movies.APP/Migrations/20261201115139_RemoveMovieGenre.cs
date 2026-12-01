using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Movies.APP.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMovieGenre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GenreId",
                table: "Movies",
                type: "INTEGER",
                nullable: true);

            // Keep existing catalog data: a movie with links keeps its first
            // genre, and movies without a link receive an Uncategorized genre.
            migrationBuilder.Sql(
                "INSERT INTO \"Genres\" (\"Name\") " +
                "SELECT 'Uncategorized' " +
                "WHERE EXISTS (SELECT 1 FROM \"Movies\") " +
                "AND NOT EXISTS (SELECT 1 FROM \"Genres\" WHERE \"Name\" = 'Uncategorized') " +
                "AND EXISTS (SELECT 1 FROM \"Movies\" m WHERE NOT EXISTS " +
                "(SELECT 1 FROM \"MovieGenres\" mg WHERE mg.\"MovieId\" = m.\"Id\"));");

            migrationBuilder.Sql(
                "UPDATE \"Movies\" SET \"GenreId\" = " +
                "(SELECT MIN(\"GenreId\") FROM \"MovieGenres\" " +
                "WHERE \"MovieGenres\".\"MovieId\" = \"Movies\".\"Id\") " +
                "WHERE EXISTS (SELECT 1 FROM \"MovieGenres\" " +
                "WHERE \"MovieGenres\".\"MovieId\" = \"Movies\".\"Id\");");

            migrationBuilder.Sql(
                "UPDATE \"Movies\" SET \"GenreId\" = (SELECT MIN(\"Id\") FROM \"Genres\") " +
                "WHERE \"GenreId\" IS NULL;");

            migrationBuilder.DropTable(
                name: "MovieGenres");

            migrationBuilder.CreateIndex(
                name: "IX_Movies_GenreId",
                table: "Movies",
                column: "GenreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MovieGenres",
                columns: table => new
                {
                    MovieId = table.Column<int>(type: "INTEGER", nullable: false),
                    GenreId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieGenres", x => new { x.MovieId, x.GenreId });
                    table.ForeignKey(
                        name: "FK_MovieGenres_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieGenres_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(
                "INSERT INTO \"MovieGenres\" (\"MovieId\", \"GenreId\") " +
                "SELECT \"Id\", \"GenreId\" FROM \"Movies\";");

            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies");

            migrationBuilder.DropIndex(
                name: "IX_Movies_GenreId",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "GenreId",
                table: "Movies");

            migrationBuilder.CreateIndex(
                name: "IX_MovieGenres_GenreId",
                table: "MovieGenres",
                column: "GenreId");
        }
    }
}
