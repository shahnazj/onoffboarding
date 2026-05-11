using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnOffboardingApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedCaseAdminToCases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [CaseResources] SET [Status] = N'Granted' WHERE [Status] = N'Completed';");
            migrationBuilder.Sql(
                "UPDATE [CaseResources] SET [Status] = N'CantBeGranted' WHERE [Status] = N'Skipped';");

            migrationBuilder.AddColumn<int>(
                name: "AssignedCaseAdminId",
                table: "Cases",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cases_AssignedCaseAdminId",
                table: "Cases",
                column: "AssignedCaseAdminId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_Users_AssignedCaseAdminId",
                table: "Cases",
                column: "AssignedCaseAdminId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [CaseResources] SET [Status] = N'Completed' WHERE [Status] = N'Granted';");
            migrationBuilder.Sql(
                "UPDATE [CaseResources] SET [Status] = N'Skipped' WHERE [Status] = N'CantBeGranted';");

            migrationBuilder.DropForeignKey(
                name: "FK_Cases_Users_AssignedCaseAdminId",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_AssignedCaseAdminId",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "AssignedCaseAdminId",
                table: "Cases");
        }
    }
}
