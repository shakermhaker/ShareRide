using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ShareRide.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedRideApps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RideApps",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "IsDeleted", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "Martı" },
                    { 2, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "Uber" },
                    { 3, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "Yandex Go" },
                    { 4, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "BiTaksi" },
                    { 5, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "iTaksi" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RideApps",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RideApps",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RideApps",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RideApps",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RideApps",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
