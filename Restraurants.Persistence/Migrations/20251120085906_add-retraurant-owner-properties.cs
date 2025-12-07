using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restraurants.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addretraurantownerproperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerId",
                table: "Restraurants",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("Update Restraurants set OwnerId = (Select id from AspNetUsers where Email = 'admin@gmail.com')");
            migrationBuilder.CreateIndex(
                name: "IX_Restraurants_OwnerId",
                table: "Restraurants",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Restraurants_AspNetUsers_OwnerId",
                table: "Restraurants",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Restraurants_AspNetUsers_OwnerId",
                table: "Restraurants");

            migrationBuilder.DropIndex(
                name: "IX_Restraurants_OwnerId",
                table: "Restraurants");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Restraurants");
        }
    }
}
