using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnOffboardingApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OffboardingResourceStatusesAndRemoveCaseCancelled : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [Cases] SET [Status] = N'Pending' WHERE [Status] = N'Cancelled';");

            migrationBuilder.Sql(
                """
                UPDATE cr
                SET cr.[Status] = N'Revoked'
                FROM [CaseResources] AS cr
                INNER JOIN [Cases] AS c ON c.[Id] = cr.[CaseId]
                WHERE c.[CaseType] = N'Offboarding' AND cr.[Status] = N'Granted';
                """);

            migrationBuilder.Sql(
                """
                UPDATE cr
                SET cr.[Status] = N'CantBeRevoked'
                FROM [CaseResources] AS cr
                INNER JOIN [Cases] AS c ON c.[Id] = cr.[CaseId]
                WHERE c.[CaseType] = N'Offboarding' AND cr.[Status] = N'CantBeGranted';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE cr
                SET cr.[Status] = N'Granted'
                FROM [CaseResources] AS cr
                INNER JOIN [Cases] AS c ON c.[Id] = cr.[CaseId]
                WHERE c.[CaseType] = N'Offboarding' AND cr.[Status] = N'Revoked';
                """);

            migrationBuilder.Sql(
                """
                UPDATE cr
                SET cr.[Status] = N'CantBeGranted'
                FROM [CaseResources] AS cr
                INNER JOIN [Cases] AS c ON c.[Id] = cr.[CaseId]
                WHERE c.[CaseType] = N'Offboarding' AND cr.[Status] = N'CantBeRevoked';
                """);
        }
    }
}
