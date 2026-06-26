using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNavigationProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("1c012151-1f69-4e13-ba83-263ef1df0a3b"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("3a3838c4-bc3b-43d1-9dc6-b71fa079524c"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("4aa0a579-70a6-4ff9-b676-e87d61d63234"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("50076806-37dc-406e-8b24-dc9fed42628e"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("559db212-0bd4-41bf-bc2f-4d7591ea34d4"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("7f16d025-eb4c-45f9-b37e-f573d5b34599"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("d21facbd-2f5b-42a9-806e-062fd5d41d69"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("e38afb23-c287-4ea0-bd4d-0a909783fc42"));

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name", "ParentGenreId" },
                values: new object[,]
                {
                    { new Guid("0c2f69e6-7f15-4e3a-8a6e-321c82b1a378"), "Rally", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("2fcd25f4-7855-4748-9ac3-0a75583a4668"), "Arcade", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("6c245467-efae-43b4-a3dc-79adf80f64f7"), "TBS", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("87d4ed8f-f6f3-4d5b-844d-31e5bb714a9a"), "TPS", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("8d491009-19bd-45cc-aacb-da460dd99010"), "Formula", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("d9753199-32d4-4fb2-9e12-d107e6ea75ca"), "RTS", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("da23a20a-d30d-48eb-a69a-69a02d23a5e8"), "Off-road", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("e5c5d0e1-5a08-4f8d-b937-55b888e786d5"), "FPS", new Guid("55555555-5555-5555-5555-555555555555") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("0c2f69e6-7f15-4e3a-8a6e-321c82b1a378"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("2fcd25f4-7855-4748-9ac3-0a75583a4668"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("6c245467-efae-43b4-a3dc-79adf80f64f7"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("87d4ed8f-f6f3-4d5b-844d-31e5bb714a9a"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("8d491009-19bd-45cc-aacb-da460dd99010"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("d9753199-32d4-4fb2-9e12-d107e6ea75ca"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("da23a20a-d30d-48eb-a69a-69a02d23a5e8"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("e5c5d0e1-5a08-4f8d-b937-55b888e786d5"));

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name", "ParentGenreId" },
                values: new object[,]
                {
                    { new Guid("1c012151-1f69-4e13-ba83-263ef1df0a3b"), "FPS", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("3a3838c4-bc3b-43d1-9dc6-b71fa079524c"), "Formula", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("4aa0a579-70a6-4ff9-b676-e87d61d63234"), "TPS", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("50076806-37dc-406e-8b24-dc9fed42628e"), "TBS", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("559db212-0bd4-41bf-bc2f-4d7591ea34d4"), "Arcade", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("7f16d025-eb4c-45f9-b37e-f573d5b34599"), "RTS", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("d21facbd-2f5b-42a9-806e-062fd5d41d69"), "Off-road", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("e38afb23-c287-4ea0-bd4d-0a909783fc42"), "Rally", new Guid("44444444-4444-4444-4444-444444444444") }
                });
        }
    }
}
