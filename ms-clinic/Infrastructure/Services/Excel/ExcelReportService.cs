using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;
using ClosedXML.Excel;
using Domain.Entities;
using System.IO;


namespace Infrastructure.Services.Excel
{
    public class ExcelReportService : IExcelReportService
    {

        public byte[] GenerateMedicineReport(
            IEnumerable<ClinicMedicine> expiredMedicines,
            IEnumerable<ClinicMedicine> nearExpirationMedicines, IEnumerable<ClinicMedicine> lowStockMedicines)
        {
            using var workbook = new XLWorkbook();

            // Hoja 1
            var expiredSheet = workbook.Worksheets.Add("Vencidos");

            expiredSheet.Cell(1, 1).Value = "Medicamento";
            expiredSheet.Cell(1, 2).Value = "Clínica";
            expiredSheet.Cell(1, 3).Value = "Fecha de vencimiento";
            expiredSheet.Cell(1, 4).Value = "Stock";

            int row = 2;

            foreach (var medicine in expiredMedicines)
            {
                expiredSheet.Cell(row, 1).Value = medicine.Medicine.Name;
                expiredSheet.Cell(row, 2).Value = medicine.Clinic.Name;
                expiredSheet.Cell(row, 3).Value = medicine.ExpirationDate;
                expiredSheet.Cell(row, 4).Value = medicine.Stock;

                row++;
            }

            // Hoja 2
            var nearSheet = workbook.Worksheets.Add("Próximos a vencer");

            nearSheet.Cell(1, 1).Value = "Medicamento";
            nearSheet.Cell(1, 2).Value = "Clínica";
            nearSheet.Cell(1, 3).Value = "Fecha de vencimiento";
            nearSheet.Cell(1, 4).Value = "Stock";

            row = 2;

            foreach (var medicine in nearExpirationMedicines)
            {
                nearSheet.Cell(row, 1).Value = medicine.Medicine.Name;
                nearSheet.Cell(row, 2).Value = medicine.Clinic.Name;
                nearSheet.Cell(row, 3).Value = medicine.ExpirationDate;
                nearSheet.Cell(row, 4).Value = medicine.Stock;

                row++;
            }


            var stockSheet = workbook.Worksheets.Add("Stock mínimo");

            stockSheet.Cell(1, 1).Value = "Medicamento";
            stockSheet.Cell(1, 2).Value = "Clínica";
            stockSheet.Cell(1, 3).Value = "Stock actual";
            stockSheet.Cell(1, 4).Value = "Stock mínimo";

            row = 2;

            foreach (var medicine in lowStockMedicines)
            {
                stockSheet.Cell(row, 1).Value = medicine.Medicine.Name;
                stockSheet.Cell(row, 2).Value = medicine.Clinic.Name;
                stockSheet.Cell(row, 3).Value = medicine.Stock;
                stockSheet.Cell(row, 4).Value = medicine.MinStock;
                row++;
            }






            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }


    }
}