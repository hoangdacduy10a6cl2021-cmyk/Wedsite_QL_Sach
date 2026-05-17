using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wedsite_QL_Sach.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.AlterColumn<string>(
                name: "FileUrl",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "FileUrl", "Language", "Title" },
                values: new object[] { new DateTime(2026, 5, 17, 23, 10, 42, 65, DateTimeKind.Local).AddTicks(5884), "Самый известный в мире учебник английской грамматики.", null, "Тьенг Ань", "Английская грамматика в действии" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "FileUrl", "Language" },
                values: new object[] { new DateTime(2026, 5, 17, 23, 10, 42, 65, DateTimeKind.Local).AddTicks(5906), "Основы русского языка для начинающих", null, "Русский" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "FileUrl",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Icon", "Name", "Slug" },
                values: new object[,]
                {
                    { 4, "📊", "Báo cáo", "bao-cao" },
                    { 5, "💻", "Đồ án", "do-an" }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "FileUrl", "Language", "Title" },
                values: new object[] { new DateTime(2026, 5, 17, 22, 11, 10, 171, DateTimeKind.Local).AddTicks(9299), "Sách ngữ pháp tiếng Anh nổi tiếng nhất thế giới", "/files/eng-grammar.pdf", "Tiếng Anh", "English Grammar in Use" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description", "FileUrl", "Language" },
                values: new object[] { new DateTime(2026, 5, 17, 22, 11, 10, 171, DateTimeKind.Local).AddTicks(9323), "Tiếng Nga căn bản cho người mới bắt đầu", "/files/russian-basic.pdf", "Tiếng Nga" });
        }
    }
}
