using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class StaffUsernameUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_staffs_username",
                table: "staffs");

            migrationBuilder.CreateIndex(
                name: "ix_staffs_username",
                table: "staffs",
                column: "username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_staffs_username",
                table: "staffs");

            migrationBuilder.CreateIndex(
                name: "ix_staffs_username",
                table: "staffs",
                column: "username");
        }
    }
}
