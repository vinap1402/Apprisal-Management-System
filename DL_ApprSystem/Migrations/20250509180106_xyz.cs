using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DL_ApprSystem.Migrations
{
    /// <inheritdoc />
    public partial class xyz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "assessmentDetails",
                columns: table => new
                {
                    AssessmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AsssessmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssmtDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_assessmentDetails", x => x.AssessmentID);
                });

            migrationBuilder.CreateTable(
                name: "caseStudySolutionDetails",
                columns: table => new
                {
                    CSID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseStudy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssessmentID = table.Column<int>(type: "int", nullable: false),
                    Soln1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comp1 = table.Column<int>(type: "int", nullable: false),
                    Soln2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comp2 = table.Column<int>(type: "int", nullable: false),
                    Soln3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comp3 = table.Column<int>(type: "int", nullable: false),
                    Soln4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comp4 = table.Column<int>(type: "int", nullable: false),
                    IsReviewed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_caseStudySolutionDetails", x => x.CSID);
                });

            migrationBuilder.CreateTable(
                name: "CompetencyAssessmentDetail",
                columns: table => new
                {
                    ResponseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentID = table.Column<int>(type: "int", nullable: false),
                    CSID = table.Column<int>(type: "int", nullable: false),
                    SolutionID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetencyAssessmentDetail", x => x.ResponseID);
                });

            migrationBuilder.CreateTable(
                name: "competencyMasterDetails",
                columns: table => new
                {
                    CID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_competencyMasterDetails", x => x.CID);
                });

            migrationBuilder.CreateTable(
                name: "errorLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StackTrace = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InnerException = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoggedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_errorLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "roleDetails",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roleDetails", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "userDetails",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 50, nullable: false),
                    EmpID = table.Column<string>(type: "varchar(50)", nullable: false),
                    Email = table.Column<string>(type: "varchar(50)", nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(50)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "varchar(50)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    PasswordChangeDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_userDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_userDetails_roleDetails_RoleID",
                        column: x => x.RoleID,
                        principalTable: "roleDetails",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "competencyMasterDetails",
                columns: new[] { "CID", "CDescription", "CreatedBy", "CreatedOn" },
                values: new object[,]
                {
                    { 1, "Technical skill", "system", new DateTime(2025, 5, 9, 20, 1, 5, 824, DateTimeKind.Local).AddTicks(1089) },
                    { 2, "Managerial skill", "system", new DateTime(2025, 5, 9, 20, 1, 5, 826, DateTimeKind.Local).AddTicks(3508) },
                    { 3, "Leading skill", "system", new DateTime(2025, 5, 9, 20, 1, 5, 826, DateTimeKind.Local).AddTicks(3531) },
                    { 4, "Communication skill", "system", new DateTime(2025, 5, 9, 20, 1, 5, 826, DateTimeKind.Local).AddTicks(3535) },
                    { 5, "Cust interaction skill", "system", new DateTime(2025, 5, 9, 20, 1, 5, 826, DateTimeKind.Local).AddTicks(3538) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_userDetails_RoleID",
                table: "userDetails",
                column: "RoleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "assessmentDetails");

            migrationBuilder.DropTable(
                name: "caseStudySolutionDetails");

            migrationBuilder.DropTable(
                name: "CompetencyAssessmentDetail");

            migrationBuilder.DropTable(
                name: "competencyMasterDetails");

            migrationBuilder.DropTable(
                name: "errorLogs");

            migrationBuilder.DropTable(
                name: "userDetails");

            migrationBuilder.DropTable(
                name: "roleDetails");
        }
    }
}
