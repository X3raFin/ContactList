using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContactListBackend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BusinessSubCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessSubCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Contacts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    LastName = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    BusinessSubCategoryId = table.Column<int>(type: "integer", nullable: true),
                    OtherCategory = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contacts_BusinessSubCategories_BusinessSubCategoryId",
                        column: x => x.BusinessSubCategoryId,
                        principalTable: "BusinessSubCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contacts_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "BusinessSubCategories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Boss" },
                    { 2, "Client" },
                    { 3, "Employee" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Business" },
                    { 2, "Personal" },
                    { 3, "Other" }
                });

            migrationBuilder.InsertData(
                table: "Contacts",
                columns: new[] { "Id", "BusinessSubCategoryId", "CategoryId", "DateOfBirth", "Email", "LastName", "Name", "OtherCategory", "PasswordHash", "PhoneNumber" },
                values: new object[,]
                {
                    { 1L, 1, 1, new DateOnly(1985, 3, 14), "anna.kowalska@example.com", "Kowalska", "Anna", null, "AQAAAAIAAYagAAAAEJbOtJsxO8A3M7xl1iwReO8GnMyiQoqZvt1OdOOMYGZpmaiUGJxMvo7Q06l0V5QPvQ==", "+48 500 100 101" },
                    { 2L, 2, 1, new DateOnly(1990, 7, 2), "piotr.nowak@example.com", "Nowak", "Piotr", null, "AQAAAAIAAYagAAAAECjkVObNYpbIFEIzXedRw3MZdPqrFcutz9FwPxLDyzZSU8uxymrImPV+ZjRSn6C1Mg==", "+48 500 100 102" },
                    { 3L, 3, 1, new DateOnly(1996, 11, 23), "katarzyna.wisniewska@example.com", "Wiśniewska", "Katarzyna", null, "AQAAAAIAAYagAAAAEEFZSP6yEzw3K43gIef7CEgaJglapalv2UWVFRkhQwx8p0BPizYWyaQe5IhZNghUyA==", "+48 500 100 103" },
                    { 4L, 2, 1, new DateOnly(1978, 1, 9), "tomasz.wojcik@example.com", "Wójcik", "Tomasz", null, "AQAAAAIAAYagAAAAEMMTuL2PEkxrIclFCs8MapTUXx4apUc4otXPXBc9hI+352hrlINYE4m2we0THMYI3A==", "+48 500 100 104" },
                    { 5L, null, 2, new DateOnly(2000, 5, 30), "magdalena.kaminska@example.com", "Kamińska", "Magdalena", null, "AQAAAAIAAYagAAAAELPGcRyl3dSv8I6VQAbIShC9mE5x7uiwVT4igfowCqAMCpmzUL9M2Fjag9gJ2AKClA==", "+48 500 100 105" },
                    { 6L, null, 2, new DateOnly(1993, 9, 17), "michal.lewandowski@example.com", "Lewandowski", "Michał", null, "AQAAAAIAAYagAAAAEJXN8D4eZVYTeuIxtZ4xhn9QMbJmaxjaQRcWoHVESNDWg9/bYK9MaB6bV+sxXZZ5Sg==", "+48 500 100 106" },
                    { 7L, null, 2, new DateOnly(1988, 12, 4), "agnieszka.zielinska@example.com", "Zielińska", "Agnieszka", null, "AQAAAAIAAYagAAAAEDQJK5Ex9ctPRBLEtcgb5V+mNPXnH13/EMuU66MEKHx9VPEPR/NdygnUmO8UxRDOXg==", "+48 500 100 107" },
                    { 8L, null, 3, new DateOnly(1982, 6, 21), "pawel.szymanski@example.com", "Szymański", "Paweł", "Sąsiad", "AQAAAAIAAYagAAAAEKvaZNNMRaOPFJottlQV5duzugjvxhtpbJQOdTKetSuZChaQXdvnLa6TMic9CSp4/Q==", "+48 500 100 108" },
                    { 9L, null, 3, new DateOnly(1975, 2, 11), "joanna.dabrowska@example.com", "Dąbrowska", "Joanna", "Lekarz", "AQAAAAIAAYagAAAAEAwwvK4f0z7T5/4mSSqmSoWB9q4vKjTaAuxyEZOFOFSL8SH53KBnVtEFzUNqqpimOQ==", "+48 500 100 109" },
                    { 10L, null, 3, new DateOnly(1998, 8, 8), "krzysztof.kozlowski@example.com", "Kozłowski", "Krzysztof", "Trener", "AQAAAAIAAYagAAAAEK5P4DxWWh2XD424+dTRTdVRETV9QbLwKT+KYf00ln0Lq6KevGtkDWcRNEUqZKXdFg==", "+48 500 100 110" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BusinessSubCategories_Name",
                table: "BusinessSubCategories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_BusinessSubCategoryId",
                table: "Contacts",
                column: "BusinessSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_CategoryId",
                table: "Contacts",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_Email",
                table: "Contacts",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Contacts");

            migrationBuilder.DropTable(
                name: "BusinessSubCategories");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
