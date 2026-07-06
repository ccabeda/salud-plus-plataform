using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClinicAdminsRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClinicAdmins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClinicId = table.Column<int>(type: "int", nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicAdmins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClinicAdmins_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicAdmins_ClinicId_AdminId",
                table: "ClinicAdmins",
                columns: new[] { "ClinicId", "AdminId" },
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO ClinicAdmins (ClinicId, AdminId)
                SELECT Id, AdminId
                FROM Clinics
                WHERE AdminId > 0
                """);

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "Clinics");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "Clinics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""
                UPDATE Clinics
                SET AdminId = COALESCE((
                    SELECT TOP 1 AdminId
                    FROM ClinicAdmins
                    WHERE ClinicAdmins.ClinicId = Clinics.Id
                    ORDER BY ClinicAdmins.Id
                ), 0)
                """);

            migrationBuilder.DropTable(
                name: "ClinicAdmins");
        }
    }
}
