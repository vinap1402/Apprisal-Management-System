using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DL_ApprSystem.Migrations
{
    /// <inheritdoc />
    public partial class you : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 20, 1, 5, 824, DateTimeKind.Local).AddTicks(1089));

            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 20, 1, 5, 826, DateTimeKind.Local).AddTicks(3508));

            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 20, 1, 5, 826, DateTimeKind.Local).AddTicks(3531));

            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 20, 1, 5, 826, DateTimeKind.Local).AddTicks(3535));

            migrationBuilder.UpdateData(
                table: "competencyMasterDetails",
                keyColumn: "CID",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2025, 5, 9, 20, 1, 5, 826, DateTimeKind.Local).AddTicks(3538));
        }
    }
}
