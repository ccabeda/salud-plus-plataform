using Application.Interfaces.Services;
using Domain.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Infrastructure.Services
{
    public class PdfReportService : IPdfReportService
    {
        public byte[] GenerateMedicalHistoryPdf(MedicalHistory history)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.Size(PageSizes.A4);

                    page.Header()
                        .Text("Reporte clínico")
                        .FontSize(22)
                        .Bold();

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Spacing(10);

                            column.Item().Text($"Historial ID: {history.Id}");
                            column.Item().Text($"Paciente ID: {history.PatientId}");
                            column.Item().Text($"Profesional ID: {history.ProfessionalId}");
                            column.Item().Text($"Ejercicio ID: {(history.ExerciseId.HasValue ? history.ExerciseId.Value.ToString() : "Sin ejercicio")}");

                            column.Item().Text($"Fecha de creación: {history.CreatedAt:dd/MM/yyyy HH:mm}");
                            column.Item().Text($"Fecha de finalización: {history.EndAt:dd/MM/yyyy HH:mm}");

                            column.Item().Text($"Completado: {(history.Complete ? "Sí" : "No")}");
                            column.Item().Text($"Fallido / abandono: {(history.Failed ? "Sí" : "No")}");

                            column.Item().PaddingTop(10).Text("Detalles").Bold();
                            column.Item().Text(string.IsNullOrWhiteSpace(history.Details)
                                ? "Sin detalles cargados."
                                : history.Details);

                            column.Item().PaddingTop(10).Text($"Audio cargado: {(history.AudioData != null && history.AudioData.Length > 0 ? "Sí" : "No")}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("MS-History - Reporte generado automáticamente");
                });
            }).GeneratePdf();
        }

        public byte[] GeneratePatientMedicalHistoryPdf(IEnumerable<MedicalHistory> histories, int patientId)
        {
            var historiesList = histories.ToList();

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.Size(PageSizes.A4);

                    page.Header()
                        .Text($"Historia médica del paciente {patientId}")
                        .FontSize(22)
                        .Bold();

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Spacing(12);

                            column.Item().Text($"Cantidad de registros: {historiesList.Count}");

                            foreach (var history in historiesList)
                            {
                                column.Item().BorderBottom(1).PaddingBottom(8).Column(item =>
                                {
                                    item.Spacing(5);

                                    item.Item().Text($"Historial ID: {history.Id}").Bold();
                                    item.Item().Text($"Profesional ID: {history.ProfessionalId}");
                                    item.Item().Text($"Ejercicio ID: {(history.ExerciseId.HasValue ? history.ExerciseId.Value.ToString() : "Sin ejercicio")}");
                                    item.Item().Text($"Creado: {history.CreatedAt:dd/MM/yyyy HH:mm}");
                                    item.Item().Text($"Finalizado: {history.EndAt:dd/MM/yyyy HH:mm}");
                                    item.Item().Text($"Completado: {(history.Complete ? "Sí" : "No")}");
                                    item.Item().Text($"Fallido / abandono: {(history.Failed ? "Sí" : "No")}");
                                    item.Item().Text($"Detalles: {history.Details}");
                                });
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("MS-History - Historia médica descargable");
                });
            }).GeneratePdf();
        }

        public byte[] GenerateMetricsPdf(int year, int month, int abandonmentCount)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.Size(PageSizes.A4);

                    page.Header()
                        .Text("Reporte de métricas")
                        .FontSize(22)
                        .Bold();

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Spacing(10);

                            column.Item().Text($"Año: {year}");
                            column.Item().Text($"Mes: {month}");

                            column.Item().PaddingTop(10).Text("Métricas").Bold();

                            column.Item().Text($"Cantidad de personas marcadas con abandono: {abandonmentCount}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("MS-History - Métricas descargables");
                });
            }).GeneratePdf();
        }
    }
}
