using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projekat.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "predmet",
                columns: table => new
                {
                    PredmetID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ESPB = table.Column<int>(type: "int", nullable: false),
                    semester = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_predmet", x => x.PredmetID);
                });

            migrationBuilder.CreateTable(
                name: "student",
                columns: table => new
                {
                    StudentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BrojIndeksa = table.Column<int>(type: "int", nullable: false),
                    Smer = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    GodinaUpisa = table.Column<int>(type: "int", nullable: false),
                    GodinaStudija = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student", x => x.StudentID);
                });

            migrationBuilder.CreateTable(
                name: "ispit",
                columns: table => new
                {
                    IspitID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    PredmetID = table.Column<int>(type: "int", nullable: false),
                    Ocena = table.Column<int>(type: "int", nullable: false),
                    DatumPolaganja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IspitniRok = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ispit", x => x.IspitID);
                    table.ForeignKey(
                        name: "FK_ispit_predmet_PredmetID",
                        column: x => x.PredmetID,
                        principalTable: "predmet",
                        principalColumn: "PredmetID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ispit_student_StudentID",
                        column: x => x.StudentID,
                        principalTable: "student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ispit_PredmetID",
                table: "ispit",
                column: "PredmetID");

            migrationBuilder.CreateIndex(
                name: "IX_ispit_StudentID",
                table: "ispit",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_student_BrojIndeksa_GodinaUpisa",
                table: "student",
                columns: new[] { "BrojIndeksa", "GodinaUpisa" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ispit");

            migrationBuilder.DropTable(
                name: "predmet");

            migrationBuilder.DropTable(
                name: "student");
        }
    }
}
