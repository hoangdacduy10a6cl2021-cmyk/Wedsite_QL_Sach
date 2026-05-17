using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wedsite_QL_Sach.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CoverImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Icon", "Name", "Slug" },
                values: new object[,]
                {
                    { 1, "🇬🇧", "Sách tiếng Anh", "sach-tieng-anh" },
                    { 2, "🇷🇺", "Sách tiếng Nga", "sach-tieng-nga" },
                    { 3, "🇩🇪", "Sách tiếng Đức", "sach-tieng-duc" },
                    { 4, "📊", "Báo cáo", "bao-cao" },
                    { 5, "💻", "Đồ án", "do-an" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Author", "CategoryId", "CoverImage", "CreatedAt", "Description", "FileUrl", "IsFeatured", "Language", "Price", "Title" },
                values: new object[,]
                {
                    { 1, "Raymond Murphy", 1, "/images/eng-grammar.jpg", new DateTime(2026, 5, 17, 22, 11, 10, 171, DateTimeKind.Local).AddTicks(9299), "Sách ngữ pháp tiếng Anh nổi tiếng nhất thế giới", "/files/eng-grammar.pdf", true, "Tiếng Anh", 49000m, "English Grammar in Use" },
                    { 2, "Anna Ivanova", 2, "/images/russian-basic.jpg", new DateTime(2026, 5, 17, 22, 11, 10, 171, DateTimeKind.Local).AddTicks(9323), "Tiếng Nga căn bản cho người mới bắt đầu", "/files/russian-basic.pdf", true, "Tiếng Nga", 59000m, "Русский язык для начинающих" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
