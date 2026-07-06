using Application.Interfaces;
using ClosedXML.Excel;
using Domain.Entities;

namespace Infrastructure.Services.Excel;

public class ExcelReportService : IExcelReportService
{
    public byte[] GenerateMedicineReport(
        IEnumerable<ClinicMedicine> expiredMedicines,
        IEnumerable<ClinicMedicine> nearExpirationMedicines,
        IEnumerable<ClinicMedicine> lowStockMedicines)
    {
        using var workbook = new XLWorkbook();

        AddExpirationSheet(workbook, "Vencidos", expiredMedicines);
        AddExpirationSheet(workbook, "Próximos a vencer", nearExpirationMedicines);
        AddLowStockSheet(workbook, lowStockMedicines);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    private static void AddExpirationSheet(
        XLWorkbook workbook,
        string sheetName,
        IEnumerable<ClinicMedicine> medicines)
    {
        var sheet = workbook.Worksheets.Add(sheetName);
        AddHeaders(sheet, ["Medicamento", "Clínica", "Fecha de vencimiento", "Stock"]);

        var row = 2;

        foreach (var medicine in medicines)
        {
            sheet.Cell(row, 1).Value = medicine.Medicine.Name;
            sheet.Cell(row, 2).Value = medicine.Clinic.Name;
            sheet.Cell(row, 3).Value = medicine.ExpirationDate;
            sheet.Cell(row, 4).Value = medicine.Stock;
            row++;
        }

        sheet.Columns().AdjustToContents();
    }

    private static void AddLowStockSheet(XLWorkbook workbook, IEnumerable<ClinicMedicine> medicines)
    {
        var sheet = workbook.Worksheets.Add("Stock mínimo");
        AddHeaders(sheet, ["Medicamento", "Clínica", "Stock actual", "Stock mínimo"]);

        var row = 2;

        foreach (var medicine in medicines)
        {
            sheet.Cell(row, 1).Value = medicine.Medicine.Name;
            sheet.Cell(row, 2).Value = medicine.Clinic.Name;
            sheet.Cell(row, 3).Value = medicine.Stock;
            sheet.Cell(row, 4).Value = medicine.MinStock;
            row++;
        }

        sheet.Columns().AdjustToContents();
    }

    private static void AddHeaders(IXLWorksheet sheet, IReadOnlyList<string> headers)
    {
        for (var index = 0; index < headers.Count; index++)
        {
            var cell = sheet.Cell(1, index + 1);
            cell.Value = headers[index];
            cell.Style.Font.Bold = true;
        }
    }
}
