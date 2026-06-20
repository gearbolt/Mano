using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Mano.Migrations
{
    /// <inheritdoc />
    public partial class AddUnixUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UnixUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    DefaultGroupId = table.Column<int>(type: "integer", nullable: false),
                    CreatedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnixUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnixUsers_UnixGroups_DefaultGroupId",
                        column: x => x.DefaultGroupId,
                        principalTable: "UnixGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UnixUserGroupMemberships",
                columns: table => new
                {
                    UnixUserId = table.Column<int>(type: "integer", nullable: false),
                    UnixGroupId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnixUserGroupMemberships", x => new { x.UnixUserId, x.UnixGroupId });
                    table.ForeignKey(
                        name: "FK_UnixUserGroupMemberships_UnixGroups_UnixGroupId",
                        column: x => x.UnixGroupId,
                        principalTable: "UnixGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UnixUserGroupMemberships_UnixUsers_UnixUserId",
                        column: x => x.UnixUserId,
                        principalTable: "UnixUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UnixUserGroupMemberships_UnixGroupId",
                table: "UnixUserGroupMemberships",
                column: "UnixGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_UnixUsers_DefaultGroupId",
                table: "UnixUsers",
                column: "DefaultGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_UnixUsers_UserId",
                table: "UnixUsers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UnixUsers_Username",
                table: "UnixUsers",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UnixUserGroupMemberships");

            migrationBuilder.DropTable(
                name: "UnixUsers");
        }
    }
}
