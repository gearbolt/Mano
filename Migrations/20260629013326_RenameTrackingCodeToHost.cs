using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mano.Migrations
{
    /// <inheritdoc />
    public partial class RenameTrackingCodeToHost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Servers_TrackingCode",
                table: "Servers");

            migrationBuilder.RenameColumn(
                name: "TrackingCode",
                table: "Servers",
                newName: "Host");

            migrationBuilder.AlterColumn<string>(
                name: "Host",
                table: "Servers",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateIndex(
                name: "IX_Servers_Host",
                table: "Servers",
                column: "Host",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Servers_Host",
                table: "Servers");

            migrationBuilder.AlterColumn<string>(
                name: "Host",
                table: "Servers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.RenameColumn(
                name: "Host",
                table: "Servers",
                newName: "TrackingCode");

            migrationBuilder.CreateIndex(
                name: "IX_Servers_TrackingCode",
                table: "Servers",
                column: "TrackingCode",
                unique: true);
        }
    }
}
