using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ENTERPRISEAPPTESHEET.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMfaSecretToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MfaSecret",
                table: "Users",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999999"),
                column: "MfaSecret",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MfaSecret",
                table: "Users");
        }
    }
}
