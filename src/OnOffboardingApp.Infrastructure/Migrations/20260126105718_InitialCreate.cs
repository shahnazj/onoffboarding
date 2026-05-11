using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnOffboardingApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RequiresAdminSetup = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    SetupInstructions = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntraIdObjectId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditTrail",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: true),
                    OldValue = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditTrail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditTrail_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Cases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    CreatedByManagerId = table.Column<int>(type: "int", nullable: false),
                    LastModifiedByAdminId = table.Column<int>(type: "int", nullable: true),
                    CaseType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EmployeeFirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmployeeLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmployeePersonalIdNumber = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    EmployeeEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EmployeeMobileNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmployeeCompany = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeJobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmploymentStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmploymentEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalResourcesCount = table.Column<int>(type: "int", nullable: false),
                    CompletedResourcesCount = table.Column<int>(type: "int", nullable: false),
                    AdminNotes = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cases_Users_CreatedByManagerId",
                        column: x => x.CreatedByManagerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cases_Users_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cases_Users_LastModifiedByAdminId",
                        column: x => x.LastModifiedByAdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CaseResources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    ResourceId = table.Column<int>(type: "int", nullable: false),
                    AssignedToAdminId = table.Column<int>(type: "int", nullable: true),
                    CompletedByAdminId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseResources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseResources_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseResources_Resources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "Resources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseResources_Users_AssignedToAdminId",
                        column: x => x.AssignedToAdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CaseResources_Users_CompletedByAdminId",
                        column: x => x.CompletedByAdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserResources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ResourceId = table.Column<int>(type: "int", nullable: false),
                    GrantedByCaseId = table.Column<int>(type: "int", nullable: true),
                    GrantedByAdminId = table.Column<int>(type: "int", nullable: true),
                    RevokedByCaseId = table.Column<int>(type: "int", nullable: true),
                    RevokedByAdminId = table.Column<int>(type: "int", nullable: true),
                    GrantedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserResources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserResources_Cases_GrantedByCaseId",
                        column: x => x.GrantedByCaseId,
                        principalTable: "Cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserResources_Cases_RevokedByCaseId",
                        column: x => x.RevokedByCaseId,
                        principalTable: "Cases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserResources_Resources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "Resources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserResources_Users_GrantedByAdminId",
                        column: x => x.GrantedByAdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserResources_Users_RevokedByAdminId",
                        column: x => x.RevokedByAdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserResources_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Resources",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "DisplayOrder", "IsActive", "Name", "RequiresAdminSetup", "SetupInstructions", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Productivity", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Microsoft Office 365 suite", 1, true, "Office 365", true, null, null },
                    { 2, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Credit information and company data", 2, true, "CreditSafe", true, null, null },
                    { 3, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Credit information service", 3, true, "UC", true, null, null },
                    { 4, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Credit insurance", 4, true, "Coface", true, null, null },
                    { 5, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Insurance services", 5, true, "Allianz", true, null, null },
                    { 6, "CRM", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Customer relationship management", 6, true, "HubSpot", true, null, null },
                    { 7, "Document Management", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Electronic signature", 7, true, "Scrive", true, null, null },
                    { 8, "Analytics", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Business intelligence", 8, true, "Metabase", true, null, null },
                    { 9, "Automation", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Workflow automation", 9, true, "Zapier", true, null, null },
                    { 10, "Analytics", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "KPI dashboard", 10, true, "Databox", true, null, null },
                    { 11, "Communication", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Email service", 11, true, "Ekopost", true, null, null },
                    { 12, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Accounting Resource", 12, true, "Keeros", true, null, null },
                    { 13, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Corporate banking", 13, true, "Norde Corp. Netbank", true, null, null },
                    { 14, "Internal", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Internal app", 14, true, "Finansia App", true, null, null },
                    { 15, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Accounting integration", 15, true, "Fortnox Integration", true, null, null },
                    { 16, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Accounting Resource", 16, true, "Fortnox", true, null, null },
                    { 17, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Payment processing", 17, true, "Rival (AgeraPay)", true, null, null },
                    { 18, "Marketing", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Online advertising", 18, true, "Google Ads", true, null, null },
                    { 19, "Marketing", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Social media pages", 19, true, "Facebook Pages", true, null, null },
                    { 20, "Marketing", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Instagram business", 20, true, "Instagram Business", true, null, null },
                    { 21, "Support", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Customer support", 21, true, "Zendesk", true, null, null },
                    { 22, "Support", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Customer messaging", 22, true, "Intercom", true, null, null },
                    { 23, "Communication", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Phone Resource", 23, true, "Tellit Växel / Telefoni", true, null, null },
                    { 24, "Communication", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "VoIP platform", 24, true, "Bria Teams", true, null, null },
                    { 25, "Communication", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Technical phone", 25, true, "Tellit Tech (Telefoni)", true, null, null },
                    { 26, "Communication", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Virtual phone numbers", 26, true, "Dinumero", true, null, null },
                    { 27, "Infrastructure", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Web hosting", 27, true, "Servebolt", true, null, null },
                    { 28, "Infrastructure", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Microsoft cloud platform", 28, true, "Azure", true, null, null },
                    { 29, "Infrastructure", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cloud application platform", 29, true, "Heroku", true, null, null },
                    { 30, "Data", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Data synchronization", 30, true, "Hightouch", true, null, null },
                    { 31, "Website", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Company website", 31, true, "finansia.se (WordPress)", true, null, null },
                    { 32, "HR", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Recruitment platform", 32, true, "Teamtailor", true, null, null },
                    { 33, "Internal", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Internal Resource", 33, true, "KÄK", true, null, null },
                    { 34, "Communication", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Call management", 34, true, "Callmaker", true, null, null },
                    { 35, "Finance", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Invoice scanning", 35, true, "Keeros faktura scanner", true, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditTrail_Action",
                table: "AuditTrail",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_AuditTrail_EntityType_EntityId",
                table: "AuditTrail",
                columns: new[] { "EntityType", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditTrail_Timestamp",
                table: "AuditTrail",
                column: "Timestamp",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_AuditTrail_UserId",
                table: "AuditTrail",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseResources_AssignedToAdminId",
                table: "CaseResources",
                column: "AssignedToAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseResources_CaseId_ResourceId",
                table: "CaseResources",
                columns: new[] { "CaseId", "ResourceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CaseResources_CompletedByAdminId",
                table: "CaseResources",
                column: "CompletedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseResources_ResourceId",
                table: "CaseResources",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseResources_Status",
                table: "CaseResources",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Cases_CaseType_Status",
                table: "Cases",
                columns: new[] { "CaseType", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Cases_CreatedByManagerId",
                table: "Cases",
                column: "CreatedByManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Cases_EmployeeId",
                table: "Cases",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Cases_LastModifiedByAdminId",
                table: "Cases",
                column: "LastModifiedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Cases_Status",
                table: "Cases",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Resources_IsActive_DisplayOrder",
                table: "Resources",
                columns: new[] { "IsActive", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Resources_Name",
                table: "Resources",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserResources_GrantedByAdminId",
                table: "UserResources",
                column: "GrantedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_UserResources_GrantedByCaseId",
                table: "UserResources",
                column: "GrantedByCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_UserResources_IsActive",
                table: "UserResources",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_UserResources_ResourceId",
                table: "UserResources",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_UserResources_RevokedByAdminId",
                table: "UserResources",
                column: "RevokedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_UserResources_RevokedByCaseId",
                table: "UserResources",
                column: "RevokedByCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_UserResources_UserId_ResourceId",
                table: "UserResources",
                columns: new[] { "UserId", "ResourceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_EntraIdObjectId",
                table: "Users",
                column: "EntraIdObjectId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditTrail");

            migrationBuilder.DropTable(
                name: "CaseResources");

            migrationBuilder.DropTable(
                name: "UserResources");

            migrationBuilder.DropTable(
                name: "Cases");

            migrationBuilder.DropTable(
                name: "Resources");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
