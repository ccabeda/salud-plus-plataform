using Domain.Entities;

namespace Application.Interfaces;

public interface IExcelReportService
{
    byte[] GenerateMedicineReport(
        IEnumerable<ClinicMedicine> expiredMedicines,
        IEnumerable<ClinicMedicine> nearExpirationMedicines,
        IEnumerable<ClinicMedicine> lowStockMedicines);
}
