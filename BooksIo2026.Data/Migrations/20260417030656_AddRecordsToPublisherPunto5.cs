using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BooksIo2026.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRecordsToPublisherPunto5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Publisher (Name, Country, Email, FoundedDate, IsActive) VALUES ('Martín Fierro', 'Argentina', 'info@ejemplo.com', '1872-01-01', 1)");
            migrationBuilder.Sql("INSERT INTO Publisher (Name, Country, Email, FoundedDate, IsActive) VALUES ('Don Segundo Sombra', 'Argentina', 'info@ejemplo.com', '1926-01-01', 1)");
            migrationBuilder.Sql("INSERT INTO Publisher (Name, Country, Email, FoundedDate, IsActive) VALUES ('Rayuela', 'Argentina', 'info@ejemplo.com', '1963-01-01', 1)");
            migrationBuilder.Sql("INSERT INTO Publisher (Name, Country, Email, FoundedDate, IsActive) VALUES ('Sobre héroes y tumbas', 'Argentina', 'info@ejemplo.com', '1961-01-01', 1)");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete * from Publisher");
        }
    }
}
