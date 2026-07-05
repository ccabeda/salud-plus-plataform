using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IExcelReportService
    {
        byte[] GenerateMedicineReport(
            IEnumerable<ClinicMedicine> expiredMedicines,
            IEnumerable<ClinicMedicine> nearExpirationMedicines, IEnumerable<ClinicMedicine> lowStockMedicines);



    }
}