using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace MovieApi.Data.Migrations;
public partial class NormalizeGenres : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Genres",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            }, constraints: table => table.PrimaryKey("PK_Genres", x => x.Id));
        migrationBuilder.CreateIndex(name: "IX_Genres_Name", table: "Genres", column: "Name", unique: true);
        migrationBuilder.AddColumn<int>(name: "GenreId", table: "Movies", type: "int", nullable: true);
        // Populate every existing movie's foreign key before removing the legacy text column.
        migrationBuilder.Sql("""
            INSERT INTO Genres (Name) SELECT DISTINCT Genre FROM Movies;
            UPDATE m SET GenreId = g.Id FROM Movies AS m INNER JOIN Genres AS g ON m.Genre = g.Name;
            IF EXISTS (SELECT 1 FROM Movies WHERE GenreId IS NULL)
                THROW 50001, 'Genre migration failed: a movie has no matching genre.', 1;
            """);
        migrationBuilder.AlterColumn<int>(name: "GenreId", table: "Movies", type: "int", nullable: false,
            oldClrType: typeof(int), oldType: "int", oldNullable: true);
        migrationBuilder.CreateIndex(name: "IX_Movies_GenreId", table: "Movies", column: "GenreId");
        migrationBuilder.AddForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies", column: "GenreId",
            principalTable: "Genres", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        migrationBuilder.DropColumn(name: "Genre", table: "Movies");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "Genre", table: "Movies", type: "nvarchar(100)",
            maxLength: 100, nullable: false, defaultValue: "");
        migrationBuilder.Sql("UPDATE m SET Genre = g.Name FROM Movies AS m INNER JOIN Genres AS g ON m.GenreId = g.Id;");
        migrationBuilder.DropForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies");
        migrationBuilder.DropIndex(name: "IX_Movies_GenreId", table: "Movies");
        migrationBuilder.DropColumn(name: "GenreId", table: "Movies");
        migrationBuilder.DropTable(name: "Genres");
    }
}