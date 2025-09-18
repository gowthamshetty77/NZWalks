using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedingTheData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Regions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Regions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("422e6504-ae56-488c-8b26-4f0af6f1475f"), "Medium" },
                    { new Guid("b43d117a-86d2-4de6-8541-b842afb6d0c2"), "Easy" },
                    { new Guid("d54b139b-d85b-4067-b3c8-e552e3dcb66c"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("542b9342-a4db-48b7-8217-9ba1b129145d"), "AKL", "Auckland", "https://example.com/images/auckland.jpg" },
                    { new Guid("7ff25c8b-57ec-41ab-8fe8-ab3cb8901960"), "TRG", "Tauranga", "https://example.com/images/tauranga.jpg" },
                    { new Guid("a6f3d55b-3386-4b1e-b811-9c93d61122be"), "DUD", "Dunedin", "https://example.com/images/dunedin.jpg" },
                    { new Guid("c221361c-75b3-45f4-8857-ef47bc3818a5"), "HML", "Hamilton", "https://example.com/images/hamilton.jpg" },
                    { new Guid("cd3926de-5898-4c12-ad10-ee5363ef16c4"), "CHC", "Christchurch", "https://example.com/images/christchurch.jpg" },
                    { new Guid("f7cf295f-d7d0-4444-a4b3-917ed39eb080"), "WLG", "Wellington", "https://example.com/images/wellington.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("422e6504-ae56-488c-8b26-4f0af6f1475f"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("b43d117a-86d2-4de6-8541-b842afb6d0c2"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("d54b139b-d85b-4067-b3c8-e552e3dcb66c"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("542b9342-a4db-48b7-8217-9ba1b129145d"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("7ff25c8b-57ec-41ab-8fe8-ab3cb8901960"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("a6f3d55b-3386-4b1e-b811-9c93d61122be"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("c221361c-75b3-45f4-8857-ef47bc3818a5"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("cd3926de-5898-4c12-ad10-ee5363ef16c4"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("f7cf295f-d7d0-4444-a4b3-917ed39eb080"));

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Regions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Regions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
