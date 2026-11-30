using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContactListBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreSeedContacts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Contacts",
                columns: new[] { "Id", "BusinessSubCategoryId", "CategoryId", "DateOfBirth", "Email", "LastName", "Name", "OtherCategory", "PasswordHash", "PhoneNumber" },
                values: new object[,]
                {
                    { 11L, 3, 1, new DateOnly(1991, 4, 18), "aleksandra.jankowska@example.com", "Jankowska", "Aleksandra", null, "AQAAAAIAAYagAAAAEO+BNij4hGBC91K7AFG9T/JVZ0yDhg4+Ua00xan3qaabF4cP7yfwNSJeUydx8Wt6Sw==", "+48 500 100 111" },
                    { 12L, null, 2, new DateOnly(1987, 10, 3), "marcin.mazur@example.com", "Mazur", "Marcin", null, "AQAAAAIAAYagAAAAEIsrqKoYw3KN3P8ocVGsAwNFPooH/AouHA2ekV4BpNY1stqe5jFejfAlep2V2h8pyw==", "+48 500 100 112" },
                    { 13L, 2, 1, new DateOnly(1994, 1, 27), "natalia.krawczyk@example.com", "Krawczyk", "Natalia", null, "AQAAAAIAAYagAAAAEDr9FI4Uoewr89TkX5yXMSSlifgonAHG5dxHORU3wTG6cSKpf14Ic9rQEIJ1C7Gnwg==", "+48 500 100 113" },
                    { 14L, null, 3, new DateOnly(1979, 7, 12), "grzegorz.piotrowski@example.com", "Piotrowski", "Grzegorz", "Hydraulik", "AQAAAAIAAYagAAAAELDDGILvBM0lBed+QK/LeM3yTY+KAg4hE5tVOmL/htcv6WLkoemyyUITNHf5oM+p3g==", "+48 500 100 114" },
                    { 15L, null, 2, new DateOnly(1999, 3, 9), "karolina.grabowska@example.com", "Grabowska", "Karolina", null, "AQAAAAIAAYagAAAAEKT0AE6hUzIBkwaFoUSC6rvv/z8gnFToHKDd15nlr5qkyOETdVpmahSGgGfp9kCNKQ==", "+48 500 100 115" },
                    { 16L, 1, 1, new DateOnly(1983, 11, 30), "rafal.pawlowski@example.com", "Pawłowski", "Rafał", null, "AQAAAAIAAYagAAAAEFoazRp8VUu1C7JctSnOQruxTosa4ue3h6ykmZS1PZnz80+7tbc6H76XB3CK9Zl+Ow==", "+48 500 100 116" },
                    { 17L, null, 3, new DateOnly(1992, 6, 5), "ewa.michalska@example.com", "Michalska", "Ewa", "Fryzjerka", "AQAAAAIAAYagAAAAEGsMZRT13CiEVhL+ReqPwAeL9JchdTO20weXx/FKUTbye27a16S08I79s3yGAOKWfQ==", "+48 500 100 117" },
                    { 18L, 2, 1, new DateOnly(1989, 9, 14), "lukasz.krol@example.com", "Król", "Łukasz", null, "AQAAAAIAAYagAAAAEHJzvwOlJZMGf++3aUXMO7tSZd+OLauP/7c3+94wkvR0Sech5l7hfCtZgAj1o0ed+A==", "+48 500 100 118" },
                    { 19L, null, 2, new DateOnly(1996, 2, 22), "monika.wieczorek@example.com", "Wieczorek", "Monika", null, "AQAAAAIAAYagAAAAEK1eyUFxwRrIeHwxqZqy56apMus0k0q2rz7LGJGIhh1zKALz219Bie9pVhh896SJiQ==", "+48 500 100 119" },
                    { 20L, 3, 1, new DateOnly(1981, 5, 8), "adam.jablonski@example.com", "Jabłoński", "Adam", null, "AQAAAAIAAYagAAAAEAayXeaZCC9D+DWurZrs8NEjyDnzel7cmGCW33JRF+dJb7q5lGH+h8fAlUAgSm6RbQ==", "+48 500 100 120" },
                    { 21L, null, 3, new DateOnly(1990, 12, 19), "dominika.wrobel@example.com", "Wróbel", "Dominika", "Księgowa", "AQAAAAIAAYagAAAAEAt5njxU81zclNps/MvHkmpyuZqUvZQuqfVjrp43Zsq2pXthRWnirZPUmxTvTEl/ug==", "+48 500 100 121" },
                    { 22L, null, 2, new DateOnly(1985, 8, 2), "sebastian.nowakowski@example.com", "Nowakowski", "Sebastian", null, "AQAAAAIAAYagAAAAEMSuXvjYXEx36RfJZnLHV5gJE6RZNgdiOA4CYsdi+hjyuTEItID0I6CsIEGBAGSEbw==", "+48 500 100 122" },
                    { 23L, 1, 1, new DateOnly(1997, 10, 11), "patrycja.majewska@example.com", "Majewska", "Patrycja", null, "AQAAAAIAAYagAAAAEDZNUrQcXTiyfKKn4cLqUjb9JXbsZ7apJIPMBuiefedvnOCxm7xpvK3wKsuMmv9WtA==", "+48 500 100 123" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 23L);
        }
    }
}
