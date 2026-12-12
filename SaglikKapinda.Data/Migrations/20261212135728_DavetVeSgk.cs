using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SaglikKapinda.Data.Migrations
{
    /// <inheritdoc />
    public partial class DavetVeSgk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SgkVar",
                table: "kullanicilar",
                type: "boolean",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "davet_kodlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Kod = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Rol = table.Column<int>(type: "integer", nullable: false),
                    EczaneId = table.Column<int>(type: "integer", nullable: true),
                    OlusturanYoneticiId = table.Column<int>(type: "integer", nullable: false),
                    OlusturmaZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Kullanildi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_davet_kodlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_davet_kodlari_eczaneler_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "eczaneler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_davet_kodlari_EczaneId",
                table: "davet_kodlari",
                column: "EczaneId");

            migrationBuilder.CreateIndex(
                name: "IX_davet_kodlari_Kod",
                table: "davet_kodlari",
                column: "Kod",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "davet_kodlari");

            migrationBuilder.DropColumn(
                name: "SgkVar",
                table: "kullanicilar");
        }
    }
}
