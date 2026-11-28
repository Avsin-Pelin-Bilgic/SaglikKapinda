using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SaglikKapinda.Data.Migrations
{
    /// <inheritdoc />
    public partial class Ilk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "eczaneler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Adres = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Telefon = table.Column<string>(type: "text", nullable: true),
                    Enlem = table.Column<double>(type: "double precision", nullable: false),
                    Boylam = table.Column<double>(type: "double precision", nullable: false),
                    Aktif = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eczaneler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ilaclar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Barkod = table.Column<string>(type: "text", nullable: true),
                    ListeFiyati = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SgkKarsilamaOrani = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    ReceteGerektirir = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ilaclar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Soyad = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Eposta = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    SifreHash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Telefon = table.Column<string>(type: "text", nullable: true),
                    Aktif = table.Column<bool>(type: "boolean", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    kullanici_turu = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    EczaneId = table.Column<int>(type: "integer", nullable: true),
                    Durum = table.Column<int>(type: "integer", nullable: true),
                    SonEnlem = table.Column<double>(type: "double precision", nullable: true),
                    SonBoylam = table.Column<double>(type: "double precision", nullable: true),
                    Puan = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kullanicilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_kullanicilar_eczaneler_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "eczaneler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "eczane_stoklari",
                columns: table => new
                {
                    EczaneId = table.Column<int>(type: "integer", nullable: false),
                    IlacId = table.Column<int>(type: "integer", nullable: false),
                    Adet = table.Column<int>(type: "integer", nullable: false),
                    KritikSeviye = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eczane_stoklari", x => new { x.EczaneId, x.IlacId });
                    table.ForeignKey(
                        name: "FK_eczane_stoklari_eczaneler_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "eczaneler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_eczane_stoklari_ilaclar_IlacId",
                        column: x => x.IlacId,
                        principalTable: "ilaclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "adresler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VatandasId = table.Column<int>(type: "integer", nullable: false),
                    Baslik = table.Column<string>(type: "text", nullable: false),
                    AcikAdres = table.Column<string>(type: "text", nullable: false),
                    Enlem = table.Column<double>(type: "double precision", nullable: false),
                    Boylam = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adresler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_adresler_kullanicilar_VatandasId",
                        column: x => x.VatandasId,
                        principalTable: "kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "receteler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReceteNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    VatandasId = table.Column<int>(type: "integer", nullable: false),
                    Tarih = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_receteler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_receteler_kullanicilar_VatandasId",
                        column: x => x.VatandasId,
                        principalTable: "kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "recete_ilaclari",
                columns: table => new
                {
                    ReceteId = table.Column<int>(type: "integer", nullable: false),
                    IlacId = table.Column<int>(type: "integer", nullable: false),
                    Adet = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recete_ilaclari", x => new { x.ReceteId, x.IlacId });
                    table.ForeignKey(
                        name: "FK_recete_ilaclari_ilaclar_IlacId",
                        column: x => x.IlacId,
                        principalTable: "ilaclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_recete_ilaclari_receteler_ReceteId",
                        column: x => x.ReceteId,
                        principalTable: "receteler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "siparisler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SiparisNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    VatandasId = table.Column<int>(type: "integer", nullable: false),
                    EczaneId = table.Column<int>(type: "integer", nullable: false),
                    KuryeId = table.Column<int>(type: "integer", nullable: true),
                    AdresId = table.Column<int>(type: "integer", nullable: false),
                    ReceteId = table.Column<int>(type: "integer", nullable: true),
                    Durum = table.Column<int>(type: "integer", nullable: false),
                    OlusturmaZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TeslimZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IlacTutari = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SgkIndirimi = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TeslimatUcreti = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_siparisler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_siparisler_adresler_AdresId",
                        column: x => x.AdresId,
                        principalTable: "adresler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_siparisler_eczaneler_EczaneId",
                        column: x => x.EczaneId,
                        principalTable: "eczaneler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_siparisler_kullanicilar_KuryeId",
                        column: x => x.KuryeId,
                        principalTable: "kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_siparisler_kullanicilar_VatandasId",
                        column: x => x.VatandasId,
                        principalTable: "kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_siparisler_receteler_ReceteId",
                        column: x => x.ReceteId,
                        principalTable: "receteler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "siparis_kalemleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SiparisId = table.Column<int>(type: "integer", nullable: false),
                    IlacId = table.Column<int>(type: "integer", nullable: false),
                    Adet = table.Column<int>(type: "integer", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SgkOrani = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_siparis_kalemleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_siparis_kalemleri_ilaclar_IlacId",
                        column: x => x.IlacId,
                        principalTable: "ilaclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_siparis_kalemleri_siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "eczaneler",
                columns: new[] { "Id", "Ad", "Adres", "Aktif", "Boylam", "Enlem", "Telefon" },
                values: new object[,]
                {
                    { 1, "Papatya Eczanesi", "Cumhuriyet Mah., Elazığ", true, 39.2226, 38.674799999999998, null },
                    { 2, "Gül Eczanesi", "Çaydaçıra Mah., Elazığ", true, 39.201000000000001, 38.680999999999997, null }
                });

            migrationBuilder.InsertData(
                table: "ilaclar",
                columns: new[] { "Id", "Ad", "Barkod", "ListeFiyati", "ReceteGerektirir", "SgkKarsilamaOrani" },
                values: new object[,]
                {
                    { 1, "Paracetamol 500 mg", "8690000000011", 45.00m, false, 0.80m },
                    { 2, "Augmentin 1000 mg", "8690000000028", 210.00m, true, 0.80m },
                    { 3, "Vitamin D 50.000 IU", "8690000000035", 120.00m, false, 0.00m }
                });

            migrationBuilder.InsertData(
                table: "eczane_stoklari",
                columns: new[] { "EczaneId", "IlacId", "Adet", "KritikSeviye" },
                values: new object[,]
                {
                    { 1, 1, 85, 10 },
                    { 1, 2, 6, 10 },
                    { 1, 3, 40, 10 },
                    { 2, 1, 60, 10 },
                    { 2, 2, 25, 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_adresler_VatandasId",
                table: "adresler",
                column: "VatandasId");

            migrationBuilder.CreateIndex(
                name: "IX_eczane_stoklari_IlacId",
                table: "eczane_stoklari",
                column: "IlacId");

            migrationBuilder.CreateIndex(
                name: "IX_ilaclar_Barkod",
                table: "ilaclar",
                column: "Barkod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_kullanicilar_EczaneId",
                table: "kullanicilar",
                column: "EczaneId");

            migrationBuilder.CreateIndex(
                name: "IX_kullanicilar_Eposta",
                table: "kullanicilar",
                column: "Eposta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_recete_ilaclari_IlacId",
                table: "recete_ilaclari",
                column: "IlacId");

            migrationBuilder.CreateIndex(
                name: "IX_receteler_ReceteNo",
                table: "receteler",
                column: "ReceteNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_receteler_VatandasId",
                table: "receteler",
                column: "VatandasId");

            migrationBuilder.CreateIndex(
                name: "IX_siparis_kalemleri_IlacId",
                table: "siparis_kalemleri",
                column: "IlacId");

            migrationBuilder.CreateIndex(
                name: "IX_siparis_kalemleri_SiparisId",
                table: "siparis_kalemleri",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_siparisler_AdresId",
                table: "siparisler",
                column: "AdresId");

            migrationBuilder.CreateIndex(
                name: "IX_siparisler_EczaneId",
                table: "siparisler",
                column: "EczaneId");

            migrationBuilder.CreateIndex(
                name: "IX_siparisler_KuryeId",
                table: "siparisler",
                column: "KuryeId");

            migrationBuilder.CreateIndex(
                name: "IX_siparisler_ReceteId",
                table: "siparisler",
                column: "ReceteId");

            migrationBuilder.CreateIndex(
                name: "IX_siparisler_SiparisNo",
                table: "siparisler",
                column: "SiparisNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_siparisler_VatandasId",
                table: "siparisler",
                column: "VatandasId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "eczane_stoklari");

            migrationBuilder.DropTable(
                name: "recete_ilaclari");

            migrationBuilder.DropTable(
                name: "siparis_kalemleri");

            migrationBuilder.DropTable(
                name: "ilaclar");

            migrationBuilder.DropTable(
                name: "siparisler");

            migrationBuilder.DropTable(
                name: "adresler");

            migrationBuilder.DropTable(
                name: "receteler");

            migrationBuilder.DropTable(
                name: "kullanicilar");

            migrationBuilder.DropTable(
                name: "eczaneler");
        }
    }
}
