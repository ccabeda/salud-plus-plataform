using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeMedicineUnitEnumValues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE Medicines
                SET Unit = CASE Unit
                    WHEN 'mg' THEN 'Mg'
                    WHEN 'g' THEN 'G'
                    ELSE Unit
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE Medicines
                SET Unit = CASE Unit
                    WHEN 'Mg' THEN 'mg'
                    WHEN 'G' THEN 'g'
                    ELSE Unit
                END
                """);
        }
    }
}
