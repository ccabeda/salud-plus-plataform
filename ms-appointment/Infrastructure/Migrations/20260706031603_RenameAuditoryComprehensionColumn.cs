using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameAuditoryComprehensionColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AuditoryComprehencion",
                table: "SpeechTherapyMetric",
                newName: "AuditoryComprehension");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AuditoryComprehension",
                table: "SpeechTherapyMetric",
                newName: "AuditoryComprehencion");
        }
    }
}
