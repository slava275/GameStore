using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDeleteBehaviorToRestrict : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameGenres_Genres_GenreId",
                table: "GameGenres");

            migrationBuilder.DropForeignKey(
                name: "FK_GamePlatforms_Platforms_PlatformId",
                table: "GamePlatforms");

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("0ba8af7b-428a-455c-8365-86ae6e6cb7cc"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("0eb75483-ffa5-4d80-9969-146045549c15"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("2c97412e-dcd5-4b42-8d46-3c721966a2b9"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("2dea510a-768c-4594-9167-1e65d6fb5f51"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("4068b3a8-0bd6-4c20-89c0-a3da7ef8e937"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("4d52322c-4261-4700-a130-e9c6666ed690"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("7d8bd28e-905a-4e97-8043-c12c05048d56"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("ad100672-9c77-4f36-91c7-9b4ce0b6f913"));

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

            migrationBuilder.AddForeignKey(
                name: "FK_GameGenres_Genres_GenreId",
                table: "GameGenres",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GamePlatforms_Platforms_PlatformId",
                table: "GamePlatforms",
                column: "PlatformId",
                principalTable: "Platforms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameGenres_Genres_GenreId",
                table: "GameGenres");

            migrationBuilder.DropForeignKey(
                name: "FK_GamePlatforms_Platforms_PlatformId",
                table: "GamePlatforms");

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
                    { new Guid("0ba8af7b-428a-455c-8365-86ae6e6cb7cc"), "TPS", new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("0eb75483-ffa5-4d80-9969-146045549c15"), "Off-road", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("2c97412e-dcd5-4b42-8d46-3c721966a2b9"), "TBS", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("2dea510a-768c-4594-9167-1e65d6fb5f51"), "Rally", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("4068b3a8-0bd6-4c20-89c0-a3da7ef8e937"), "RTS", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("4d52322c-4261-4700-a130-e9c6666ed690"), "Formula", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("7d8bd28e-905a-4e97-8043-c12c05048d56"), "Arcade", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("ad100672-9c77-4f36-91c7-9b4ce0b6f913"), "FPS", new Guid("55555555-5555-5555-5555-555555555555") }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_GameGenres_Genres_GenreId",
                table: "GameGenres",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GamePlatforms_Platforms_PlatformId",
                table: "GamePlatforms",
                column: "PlatformId",
                principalTable: "Platforms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
