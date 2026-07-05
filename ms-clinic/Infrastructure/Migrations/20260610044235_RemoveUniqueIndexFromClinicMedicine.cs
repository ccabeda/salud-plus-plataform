using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUniqueIndexFromClinicMedicine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClinicMedicines_ClinicId_MedicineId",
                table: "ClinicMedicines");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicMedicines_ClinicId",
                table: "ClinicMedicines",
                column: "ClinicId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClinicMedicines_ClinicId",
                table: "ClinicMedicines");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicMedicines_ClinicId_MedicineId",
                table: "ClinicMedicines",
                columns: new[] { "ClinicId", "MedicineId" },
                unique: true);
        }
    }
}
