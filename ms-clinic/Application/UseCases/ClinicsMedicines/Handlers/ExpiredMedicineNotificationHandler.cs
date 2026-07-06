using Application.Interfaces;

namespace Application.UseCases.ClinicsMedicines.Handlers;

public class ExpiredMedicineNotificationHandler : IExpiredMedicineNotificationHandler
{
    private readonly IClinicMedicineRepository _repository;
    private readonly IClinicRepository _clinicRepository;
    private readonly IMicroserviceUser _microserviceUser;
    private readonly IEmailService _emailService;
    private readonly IExcelReportService _excelReportService;

    public ExpiredMedicineNotificationHandler(
        IClinicMedicineRepository repository,
        IClinicRepository clinicRepository,
        IMicroserviceUser microserviceUser,
        IEmailService emailService,
        IExcelReportService excelReportService)
    {
        _repository = repository;
        _clinicRepository = clinicRepository;
        _microserviceUser = microserviceUser;
        _emailService = emailService;
        _excelReportService = excelReportService;
    }

    public async Task NotifyExpiredMedicinesAsync(CancellationToken ct)
    {
        var expiredMedicines = await _repository.GetExpiredMedicinesAsync(ct);
        var nearExpirationMedicines = await _repository.GetNearExpirationMedicinesAsync(ct);
        var lowStockMedicines = await _repository.GetLowStockMedicinesAsync(ct);

        var clinicIds = expiredMedicines
            .Select(x => x.Clinic.Id)
            .Union(nearExpirationMedicines.Select(x => x.Clinic.Id))
            .Union(lowStockMedicines.Select(x => x.Clinic.Id));

        foreach (var clinicId in clinicIds)
        {
            var clinicExpired = expiredMedicines
                .Where(x => x.Clinic.Id == clinicId)
                .OrderBy(x => x.Medicine.Name)
                .ToList();

            var clinicNearExpiration = nearExpirationMedicines
                .Where(x => x.Clinic.Id == clinicId)
                .OrderBy(x => x.Medicine.Name)
                .ToList();

            var clinicLowStock = lowStockMedicines
                .Where(x => x.Clinic.Id == clinicId)
                .OrderBy(x => x.Medicine.Name)
                .ToList();

            if (clinicExpired.Count == 0 &&
                clinicNearExpiration.Count == 0 &&
                clinicLowStock.Count == 0)
            {
                continue;
            }

            var clinicData = clinicExpired.FirstOrDefault()?.Clinic
                ?? clinicNearExpiration.FirstOrDefault()?.Clinic
                ?? clinicLowStock.FirstOrDefault()?.Clinic;

            if (clinicData is null)
            {
                continue;
            }

            var adminIds = await _clinicRepository.GetAdminIdsByClinicIdAsync(clinicId, ct);

            if (adminIds.Count == 0)
            {
                continue;
            }

            var excel = _excelReportService.GenerateMedicineReport(
                clinicExpired,
                clinicNearExpiration,
                clinicLowStock);

            foreach (var adminId in adminIds)
            {
                var admin = await _microserviceUser.GetUserById(adminId);

                await _emailService.SendEmailAsync(
                    admin.Email,
                    $"Reporte de medicamentos - {clinicData.Name}",
                    $"Hola,\n\n" +
                    $"Adjuntamos el reporte de medicamentos correspondiente a la clínica {clinicData.Name}.\n\n" +
                    $"El informe incluye la siguiente información:\n\n" +
                    $"- Medicamentos vencidos\n" +
                    $"- Medicamentos próximos a vencer\n" +
                    $"- Medicamentos con stock mínimo\n\n" +
                    $"Saludos cordiales,\n" +
                    $"Salud+",
                    "ReporteMedicamentos.xlsx",
                    excel);
            }
        }
    }
}
