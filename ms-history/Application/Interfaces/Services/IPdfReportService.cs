using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IPdfReportService
    {
        byte[] GenerateMedicalHistoryPdf(MedicalHistory history);

        byte[] GeneratePatientMedicalHistoryPdf(IEnumerable<MedicalHistory> histories, int patientId);

        byte[] GenerateMetricsPdf(int year, int month, int abandonmentCount);
    }
}