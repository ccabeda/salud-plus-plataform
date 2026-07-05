using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.ClinicsMedicines.Handlers
{
    public class ExpiredMedicineNotificationHandler : IExpiredMedicineNotificationHandler
    {
        private readonly IClinicMedicineRepository _repository;
        private readonly IMicroserviceUser _microserviceUser;
        private readonly IEmailService _emailService;
        private readonly IExcelReportService _excelReportService;


        public ExpiredMedicineNotificationHandler(
            IClinicMedicineRepository repository,
            IMicroserviceUser microserviceUser, IEmailService emailService, IExcelReportService excelReportService)
        {
            _repository = repository;
            _microserviceUser = microserviceUser;
            _emailService = emailService;
            _excelReportService = excelReportService;

        }

        public async Task NotifyExpiredMedicinesAsync(CancellationToken ct)
        {

            var expiredMedicines =
                await _repository.GetExpiredMedicinesAsync(ct);



            var nearExpirationMedicines =
                await _repository.GetNearExpirationMedicinesAsync(ct);


            var lowStockMedicines =
                await _repository.GetLowStockMedicinesAsync(ct);


            var clinics = expiredMedicines
                .Select(x => x.Clinic.Id)
                .Union(nearExpirationMedicines.Select(x => x.Clinic.Id))
                .Union(lowStockMedicines.Select(x => x.Clinic.Id));






            foreach (var clinicId in clinics)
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

                if (!clinicExpired.Any() &&
                    !clinicNearExpiration.Any() &&
                    !clinicLowStock.Any())
                {
                    Console.WriteLine(
                        $"La clínica con ID {clinicId} no tiene datos para reportar.");

                    continue;
                }


                var clinicData = clinicExpired.FirstOrDefault()?.Clinic
              ?? clinicNearExpiration.FirstOrDefault()?.Clinic
              ?? clinicLowStock.FirstOrDefault()?.Clinic;

                if (clinicData == null)
                {
                    continue;
                }

                var adminId = clinicData.AdminId;
                var clinicName = clinicData.Name;

                var admin =
                    await _microserviceUser.GetUserById(adminId);

                // 4. Excel con 3 hojas
                var excel =
                    _excelReportService.GenerateMedicineReport(
                        clinicExpired,
                        clinicNearExpiration,
                        clinicLowStock);

                //  Envío de email
                await _emailService.SendEmailAsync(
                    admin.Email,
                    $"Reporte de medicamentos - {clinicName}",
                    $"Hola,\n\n" +
                    $"Adjuntamos el reporte de medicamentos correspondiente a la clínica {clinicName}.\n\n" +
                    $"El informe incluye la siguiente información:\n\n" +
                    $"- Medicamentos vencidos\n" +
                    $"- Medicamentos próximos a vencer\n" +
                    $"- Medicamentos con stock mínimo\n\n" +
                    $"Saludos cordiales,\n" +
                    $"Salud+",
                    "ReporteMedicamentos.xlsx",
                    excel
                );

                Console.WriteLine(
                    $"Reporte enviado correctamente a {admin.Email}");

            }

            Console.WriteLine("Proceso finalizado.");
        }



    }
}
