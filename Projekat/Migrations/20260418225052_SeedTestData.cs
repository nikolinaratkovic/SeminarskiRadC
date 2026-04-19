using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projekat.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Insert predmeti (subjects)
            migrationBuilder.InsertData(
                table: "predmet",
                columns: new[] { "Naziv", "ESPB", "semester" },
                values: new object[,]
                {
                    { "Programiranje 1", 6, 1 },
                    { "Linearna Algebra", 6, 1 },
                    { "Diskretna Matematika", 6, 1 },
                    { "Fizika", 6, 1 },
                    { "Programiranje 2", 6, 2 },
                    { "Baze Podataka", 6, 2 },
                    { "Web Tehnologije", 6, 2 },
                    { "Račun i Analiza", 6, 2 },
                    { "Objektno Orijentisano Programiranje", 6, 3 },
                    { "Arhitektura Računara", 6, 3 },
                    { "Operativni Sistemi", 6, 4 },
                    { "Računarske Mreže", 6, 4 },
                    { "Dizajn Softvera", 6, 5 },
                    { "Veštačka Inteligencija", 6, 5 }
                });

            // Insert studenti (students)
            migrationBuilder.InsertData(
                table: "student",
                columns: new[] { "Ime", "Prezime", "BrojIndeksa", "Smer", "GodinaUpisa", "GodinaStudija" },
                values: new object[,]
                {
                    { "Marko", "Marković", 1001, "IS", 2024, 1 },
                    { "Ana", "Anić", 1002, "IS", 2024, 1 },
                    { "Petar", "Petrović", 1003, "IS", 2024, 1 },
                    { "Jelena", "Jovanović", 1004, "IS", 2024, 1 },
                    { "Nikola", "Nikolić", 1005, "EE", 2024, 1 },
                    { "Milica", "Milošević", 1006, "EE", 2024, 1 },
                    { "Stefan", "Stefanović", 1001, "IS", 2023, 2 },
                    { "Katarina", "Katarić", 1002, "IS", 2023, 2 },
                    { "Luka", "Lukić", 1003, "EE", 2023, 2 },
                    { "Tamara", "Tamašević", 1004, "EE", 2023, 2 },
                    { "Vladimir", "Vladimirović", 1001, "IS", 2022, 3 },
                    { "Danijela", "Danilović", 1002, "IS", 2022, 3 },
                    { "Aleksandar", "Aleksandrović", 1003, "EE", 2022, 3 },
                    { "Maja", "Majić", 1004, "EE", 2022, 3 },
                    { "Pavle", "Pavlović", 1001, "IS", 2021, 4 },
                    { "Mirjana", "Mirjanović", 1002, "IS", 2021, 4 }
                });

            // Insert ispiti (exams)
            migrationBuilder.InsertData(
                table: "ispit",
                columns: new[] { "StudentID", "PredmetID", "Ocena", "DatumPolaganja", "IspitniRok" },
                values: new object[,]
                {
                    // Marko (StudentID = 1)
                    { 1, 1, 8, new DateTime(2024, 2, 15), "Januar 2024" },
                    { 1, 2, 7, new DateTime(2024, 2, 20), "Januar 2024" },
                    { 1, 3, 9, new DateTime(2024, 3, 10), "Februar 2024" },
                    
                    // Ana (StudentID = 2)
                    { 2, 1, 9, new DateTime(2024, 2, 15), "Januar 2024" },
                    { 2, 2, 8, new DateTime(2024, 2, 20), "Januar 2024" },
                    { 2, 4, 7, new DateTime(2024, 3, 5), "Februar 2024" },
                    
                    // Petar (StudentID = 3)
                    { 3, 1, 6, new DateTime(2024, 2, 15), "Januar 2024" },
                    { 3, 3, 7, new DateTime(2024, 3, 10), "Februar 2024" },
                    { 3, 4, 6, new DateTime(2024, 3, 15), "Februar 2024" },
                    
                    // Jelena (StudentID = 4)
                    { 4, 1, 10, new DateTime(2024, 2, 15), "Januar 2024" },
                    { 4, 2, 9, new DateTime(2024, 2, 20), "Januar 2024" },
                    { 4, 3, 10, new DateTime(2024, 3, 10), "Februar 2024" },
                    { 4, 4, 8, new DateTime(2024, 3, 15), "Februar 2024" },
                    
                    // Nikola (StudentID = 5)
                    { 5, 1, 7, new DateTime(2024, 2, 15), "Januar 2024" },
                    { 5, 2, 6, new DateTime(2024, 2, 20), "Januar 2024" },
                    { 5, 4, 7, new DateTime(2024, 3, 15), "Februar 2024" },
                    
                    // Milica (StudentID = 6)
                    { 6, 1, 8, new DateTime(2024, 2, 15), "Januar 2024" },
                    { 6, 3, 8, new DateTime(2024, 3, 10), "Februar 2024" },
                    { 6, 4, 9, new DateTime(2024, 3, 15), "Februar 2024" },
                    
                    // Stefan (StudentID = 7)
                    { 7, 5, 8, new DateTime(2024, 5, 10), "Maj 2024" },
                    { 7, 6, 9, new DateTime(2024, 5, 15), "Maj 2024" },
                    { 7, 7, 7, new DateTime(2024, 6, 5), "Jun 2024" },
                    
                    // Katarina (StudentID = 8)
                    { 8, 5, 9, new DateTime(2024, 5, 10), "Maj 2024" },
                    { 8, 6, 8, new DateTime(2024, 5, 15), "Maj 2024" },
                    { 8, 8, 10, new DateTime(2024, 6, 5), "Jun 2024" },
                    
                    // Luka (StudentID = 9)
                    { 9, 5, 7, new DateTime(2024, 5, 10), "Maj 2024" },
                    { 9, 7, 8, new DateTime(2024, 6, 5), "Jun 2024" },
                    
                    // Tamara (StudentID = 10)
                    { 10, 5, 8, new DateTime(2024, 5, 10), "Maj 2024" },
                    { 10, 6, 7, new DateTime(2024, 5, 15), "Maj 2024" },
                    { 10, 7, 8, new DateTime(2024, 6, 5), "Jun 2024" },
                    { 10, 8, 9, new DateTime(2024, 6, 10), "Jun 2024" },
                    
                    // Vladimir (StudentID = 11)
                    { 11, 9, 9, new DateTime(2024, 3, 20), "Mart 2024" },
                    { 11, 10, 8, new DateTime(2024, 3, 25), "Mart 2024" },
                    
                    // Danijela (StudentID = 12)
                    { 12, 9, 10, new DateTime(2024, 3, 20), "Mart 2024" },
                    { 12, 10, 9, new DateTime(2024, 3, 25), "Mart 2024" },
                    
                    // Aleksandar (StudentID = 13)
                    { 13, 9, 7, new DateTime(2024, 3, 20), "Mart 2024" },
                    { 13, 10, 7, new DateTime(2024, 3, 25), "Mart 2024" },
                    
                    // Maja (StudentID = 14)
                    { 14, 9, 8, new DateTime(2024, 3, 20), "Mart 2024" },
                    { 14, 10, 8, new DateTime(2024, 3, 25), "Mart 2024" },
                    
                    // Pavle (StudentID = 15)
                    { 15, 11, 9, new DateTime(2024, 4, 10), "April 2024" },
                    { 15, 12, 8, new DateTime(2024, 4, 15), "April 2024" },
                    
                    // Mirjana (StudentID = 16)
                    { 16, 11, 10, new DateTime(2024, 4, 10), "April 2024" },
                    { 16, 12, 9, new DateTime(2024, 4, 15), "April 2024" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Delete ispiti first (due to foreign keys)
            migrationBuilder.Sql("DELETE FROM [ispit]");
            
            // Delete students
            migrationBuilder.Sql("DELETE FROM [student]");
            
            // Delete predmeti
            migrationBuilder.Sql("DELETE FROM [predmet]");
        }
    }
}
