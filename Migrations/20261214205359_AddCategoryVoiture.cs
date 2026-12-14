using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TP3_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryVoiture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryVoitureId",
                table: "Voitures",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CategoryVoitures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryVoitures", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Voitures_CategoryVoitureId",
                table: "Voitures",
                column: "CategoryVoitureId");

            migrationBuilder.AddForeignKey(
                name: "FK_Voitures_CategoryVoitures_CategoryVoitureId",
                table: "Voitures",
                column: "CategoryVoitureId",
                principalTable: "CategoryVoitures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Voitures_CategoryVoitures_CategoryVoitureId",
                table: "Voitures");

            migrationBuilder.DropTable(
                name: "CategoryVoitures");

            migrationBuilder.DropIndex(
                name: "IX_Voitures_CategoryVoitureId",
                table: "Voitures");

            migrationBuilder.DropColumn(
                name: "CategoryVoitureId",
                table: "Voitures");
        }
    }
}
