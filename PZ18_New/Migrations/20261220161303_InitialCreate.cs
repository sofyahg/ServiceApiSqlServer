using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ServiceApiSqlServer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "pz17");

            migrationBuilder.CreateTable(
                name: "Clients",
                schema: "pz17",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Masters",
                schema: "pz17",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Specialization = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                schema: "pz17",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                schema: "pz17",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    MasterId = table.Column<int>(type: "int", nullable: false),
                    StartAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appointments_Clients_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pz17",
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Masters_MasterId",
                        column: x => x.MasterId,
                        principalSchema: "pz17",
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalSchema: "pz17",
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "pz17",
                table: "Clients",
                columns: new[] { "Id", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "Анна Иванова", "+7 900 111-11-11" },
                    { 2, "Мария Петрова", "+7 900 222-22-22" },
                    { 3, "Ольга Соколова", "+7 900 333-33-33" },
                    { 4, "Иван Смирнов", "+7 900 444-44-44" },
                    { 5, "Елена Кузнецова", "+7 900 555-55-55" }
                });

            migrationBuilder.InsertData(
                schema: "pz17",
                table: "Masters",
                columns: new[] { "Id", "Name", "Specialization" },
                values: new object[,]
                {
                    { 1, "Алексей Орлов", "Стрижки" },
                    { 2, "Екатерина Волкова", "Маникюр" },
                    { 3, "Дарья Белова", "Укладки" },
                    { 4, "Наталья Морозова", "Окрашивание" },
                    { 5, "Ирина Фёдорова", "Уход" }
                });

            migrationBuilder.InsertData(
                schema: "pz17",
                table: "Services",
                columns: new[] { "Id", "DurationMinutes", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 60, "Стрижка", 1200m },
                    { 2, 90, "Маникюр", 1500m },
                    { 3, 45, "Укладка", 900m },
                    { 4, 120, "Окрашивание", 3500m },
                    { 5, 60, "Уход за волосами", 1800m }
                });

            migrationBuilder.InsertData(
                schema: "pz17",
                table: "Appointments",
                columns: new[] { "Id", "ClientId", "MasterId", "ServiceId", "StartAt", "Status" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, new DateTime(2026, 12, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), "Запланирована" },
                    { 2, 2, 2, 2, new DateTime(2026, 12, 23, 10, 0, 0, 0, DateTimeKind.Unspecified), "Запланирована" },
                    { 3, 3, 3, 3, new DateTime(2026, 12, 24, 10, 0, 0, 0, DateTimeKind.Unspecified), "Запланирована" },
                    { 4, 4, 4, 4, new DateTime(2026, 12, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), "Запланирована" },
                    { 5, 5, 5, 5, new DateTime(2026, 12, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), "Запланирована" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ClientId",
                schema: "pz17",
                table: "Appointments",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_MasterId",
                schema: "pz17",
                table: "Appointments",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ServiceId",
                schema: "pz17",
                table: "Appointments",
                column: "ServiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments",
                schema: "pz17");

            migrationBuilder.DropTable(
                name: "Clients",
                schema: "pz17");

            migrationBuilder.DropTable(
                name: "Masters",
                schema: "pz17");

            migrationBuilder.DropTable(
                name: "Services",
                schema: "pz17");
        }
    }
}
