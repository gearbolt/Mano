using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Mano.Migrations
{
    /// <inheritdoc />
    public partial class FreshServerUserDesign : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Servers_Host",
                table: "Servers");

            migrationBuilder.DropColumn(
                name: "Host",
                table: "Servers");

            migrationBuilder.AddColumn<string>(
                name: "HostName",
                table: "Servers",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrackingCode",
                table: "Servers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "UserServerAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UnixUserId = table.Column<int>(type: "integer", nullable: false),
                    ServerId = table.Column<int>(type: "integer", nullable: false),
                    AssignedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RemovedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserServerAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserServerAssignments_Servers_ServerId",
                        column: x => x.ServerId,
                        principalTable: "Servers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserServerAssignments_UnixUsers_UnixUserId",
                        column: x => x.UnixUserId,
                        principalTable: "UnixUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Servers_HostName",
                table: "Servers",
                column: "HostName");

            migrationBuilder.CreateIndex(
                name: "IX_Servers_TrackingCode",
                table: "Servers",
                column: "TrackingCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserServerAssignments_ServerId",
                table: "UserServerAssignments",
                column: "ServerId");

            migrationBuilder.CreateIndex(
                name: "IX_UserServerAssignments_UnixUserId_ServerId",
                table: "UserServerAssignments",
                columns: new[] { "UnixUserId", "ServerId" },
                unique: true,
                filter: "\"RemovedUtc\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserServerAssignments_UnixUserId_ServerId_RemovedUtc",
                table: "UserServerAssignments",
                columns: new[] { "UnixUserId", "ServerId", "RemovedUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserServerAssignments");

            migrationBuilder.DropIndex(
                name: "IX_Servers_HostName",
                table: "Servers");

            migrationBuilder.DropIndex(
                name: "IX_Servers_TrackingCode",
                table: "Servers");

            migrationBuilder.DropColumn(
                name: "HostName",
                table: "Servers");

            migrationBuilder.DropColumn(
                name: "TrackingCode",
                table: "Servers");

            migrationBuilder.AddColumn<string>(
                name: "Host",
                table: "Servers",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Servers_Host",
                table: "Servers",
                column: "Host",
                unique: true);
        }
    }
}
