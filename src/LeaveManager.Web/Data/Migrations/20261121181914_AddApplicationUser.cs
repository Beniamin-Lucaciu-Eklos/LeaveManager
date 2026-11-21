using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LeaveManager.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b9c3b1a4-5cee-47b0-90da-8596a8ffff10");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c00f7dfb-cfdf-49e0-abdc-431186bfd196");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "f92a4a15-cbce-418d-a2f7-6fbbb42b6bec", "01a1fdaa-f55a-7b44-84db-ca341423ec73" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "f92a4a15-cbce-418d-a2f7-6fbbb42b6bec");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01a1fdaa-f55a-7b44-84db-ca341423ec73");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateOfBirth",
                table: "AspNetUsers",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "b9c3b1a4-5cee-47b0-90da-8596a8ffff10", "c8f2b3ba-198c-4ad2-a09f-78b47f237182", "Supervisor", "SUPERVISOR" },
                    { "c00f7dfb-cfdf-49e0-abdc-431186bfd196", "d1cfa836-693d-4a06-bc89-ceae40755bb7", "Employee", "EMPLOYEE" },
                    { "f92a4a15-cbce-418d-a2f7-6fbbb42b6bec", "1f33263a-a55c-42b7-9f4b-26653ae0ed0f", "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "01a1fdaa-f55a-7b44-84db-ca341423ec73", 0, "4f10c8be-882c-4987-891f-d495b3054183", "admin@localhost.com", true, false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEBUcplBRRwb7y+WGDUPH64iATE6lJHsD27adTF7M3v+8St3ugXSeYw12IdUrADKh2A==", null, false, "3ea5475c-bef9-4dce-a75e-856f423db8ec", false, "admin@localhost.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "f92a4a15-cbce-418d-a2f7-6fbbb42b6bec", "01a1fdaa-f55a-7b44-84db-ca341423ec73" });
        }
    }
}
