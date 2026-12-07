using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechStore.Migrations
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
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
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
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AddedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Центральні процесори для настільних комп'ютерів", "Процесори" },
                    { 2, "Дискретні графічні адаптери", "Відеокарти" },
                    { 3, "Системні плати різних форматів і сокетів", "Материнські плати" },
                    { 4, "Модулі пам'яті DDR4 і DDR5", "Оперативна пам'ять" },
                    { 5, "SSD та жорсткі диски", "Накопичувачі" },
                    { 6, "Монітори для роботи та ігор", "Монітори" },
                    { 7, "Миші, клавіатури та інші пристрої введення", "Периферія" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "AddedOn", "CategoryId", "Description", "Name", "Price", "Quantity", "Sku" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "6 ядер, 12 потоків, сокет AM5", "AMD Ryzen 5 7600", 8499m, 14, "CPU-0001" },
                    { 2, new DateTime(2026, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "10 ядер, сокет LGA1700", "Intel Core i5-13400F", 8199m, 9, "CPU-0002" },
                    { 3, new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "8 ГБ GDDR6, для ігор у Full HD", "NVIDIA GeForce RTX 4060", 15999m, 3, "GPU-0001" },
                    { 4, new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "формат mATX, сокет AM5, DDR5", "ASUS PRIME B650M-K", 5799m, 11, "MBO-0001" },
                    { 5, new DateTime(2026, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "DDR5, 5600 МГц, один модуль", "Kingston Fury Beast 16 ГБ", 2899m, 32, "RAM-0001" },
                    { 6, new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "SSD NVMe M.2, читання до 3500 МБ/с", "Samsung 980 1 ТБ", 3999m, 18, "SSD-0001" },
                    { 7, new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, "27 дюймів, IPS, Full HD, 75 Гц", "LG 27MP400", 6299m, 4, "MON-0001" },
                    { 8, new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, "ігрова миша, 8000 DPI", "Logitech G102", 899.50m, 25, "MSE-0001" },
                    { 9, new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, "механічна клавіатура з RGB-підсвічуванням", "Corsair K70 RGB Pro", 5499m, 7, "KBD-0001" },
                    { 10, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "жорсткий диск 3,5 дюйма, 7200 об/хв", "Seagate Barracuda 2 ТБ", 2299m, 2, "HDD-0001" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);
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
