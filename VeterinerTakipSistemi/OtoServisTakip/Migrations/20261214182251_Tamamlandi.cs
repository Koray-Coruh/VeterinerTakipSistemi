using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerTakipSistemi.Migrations
{
    /// <inheritdoc />
    public partial class Tamamlandi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EvcilHayvanlar_AspNetUsers_SahipId",
                table: "EvcilHayvanlar");

            migrationBuilder.DropIndex(
                name: "IX_EvcilHayvanlar_SahipId",
                table: "EvcilHayvanlar");

            migrationBuilder.DropColumn(
                name: "FotoUrl",
                table: "EvcilHayvanlar");

            migrationBuilder.AlterColumn<string>(
                name: "SahipId",
                table: "EvcilHayvanlar",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Irk",
                table: "EvcilHayvanlar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "EvcilHayvanlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SahipId",
                table: "EvcilHayvanlar",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Irk",
                table: "EvcilHayvanlar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "EvcilHayvanlar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "FotoUrl",
                table: "EvcilHayvanlar",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EvcilHayvanlar_SahipId",
                table: "EvcilHayvanlar",
                column: "SahipId");

            migrationBuilder.AddForeignKey(
                name: "FK_EvcilHayvanlar_AspNetUsers_SahipId",
                table: "EvcilHayvanlar",
                column: "SahipId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
