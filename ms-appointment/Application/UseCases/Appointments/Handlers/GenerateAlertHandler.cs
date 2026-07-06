using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Application.UseCases.AuditLogs.Commands;
using Application.UseCases.Sessions.Commands;
using Domain.Entities;
using OfficeOpenXml;
using System.Text.Json;

namespace Application.UseCases.Appointments.Handlers
{
    public class GenerateAlertHandler : IGenerateAlertHandler
    {
        private readonly IRepositoryAppointmentQuery _repositoryAppointmentQuery;
        private readonly IRepositoryAppointmentCommand _repositoryAppointmentCommand;
        private readonly IMicroserviceUser _microserviceUser;
        private readonly IEmailService _emailService;
        private readonly IWhatsAppService _whatsAppService;
        private readonly IMicroserviceHistory _microserviceHistory;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IClinicContext _clinicContext;

        public GenerateAlertHandler(
            IRepositoryAppointmentQuery repositoryAppointmentQuery,
            IMicroserviceUser microserviceUser,
            IEmailService emailService,
            IMicroserviceHistory microserviceHistory,
            IWhatsAppService whatsAppService,
            IRepositoryAppointmentCommand repositoryAppointmentCommand,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider,
            IClinicContext clinicContext)
        {
            _repositoryAppointmentQuery = repositoryAppointmentQuery;
            _repositoryAppointmentCommand=repositoryAppointmentCommand;
            _microserviceUser = microserviceUser;
            _emailService = emailService;
            _microserviceHistory = microserviceHistory;
            _whatsAppService = whatsAppService;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
            _clinicContext = clinicContext;

            ExcelPackage.License.SetNonCommercialPersonal("Salud+");
        }

        public async Task HandleAsync(CancellationToken ct)
        {

            var token = await _microserviceUser.GetTokenAsync();
            var appointmentsDataGrouped = await _repositoryAppointmentQuery.GetAppointmentsForAbsenceAlertAsync(ct);

            var patientsIds = appointmentsDataGrouped.Keys.ToList();

            var patientsData = await _microserviceUser.GetPatientDataFromPatientsIdsAsync(patientsIds, token);
            var patientsDictionary = patientsData.ToDictionary(p => p.PatientId);

            var patientsAlerts = appointmentsDataGrouped
                .Where(a => patientsDictionary.ContainsKey(a.Key))
                .Select(a =>
                {
                    var patient = patientsDictionary[a.Key];
                    var lastAbsenceDate = a.Value.First().StartAt;

                    return new AlertPatientAbsenceDto
                    {
                        PatientId = a.Key,
                        UserId = patient.UserId,
                        PatientFullName = patient.FullName ?? string.Empty,
                        PatientEmail = patient.Email ?? string.Empty,
                        LastAbsence = lastAbsenceDate
                    };
                }).ToList();
            await _unitOfWork.BeginTransactionAsync(ct);

            try
            {
                await this.SendMails(patientsAlerts, token, ct);

                await this.SendWhatsApps(patientsAlerts);

                await _microserviceUser.AddPointsToPatientsByIdsAsync(patientsIds, -20, token);

                var auditlogs = this.MapToAuditLogs(patientsAlerts);
                await _microserviceHistory.CreateAuditLogsByBulkAsync(auditlogs, token);

                var appointmentsIds = appointmentsDataGrouped.Values
                    .SelectMany(l => l.Select(a => a.AppointmentId))
                    .ToList();

                await _repositoryAppointmentCommand.MarkAppointmentsAsChecked(appointmentsIds, ct);

                await _unitOfWork.CommitTransactionAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(ct);
                throw;
            }
        }

        private async Task SendMails(List<AlertPatientAbsenceDto> patientsAlerts, string token, CancellationToken ct)
        {

            var excelBytes = await this.GenerateExcel(patientsAlerts);

            var secretaries = await _microserviceUser.GetSecretariesByClinicIdAsync(_clinicContext.ClinicId, token);

            string subject = "Alerta de 2 inasistencias";
            string body = $"Hola, adjuntamos el listado automático con los {patientsAlerts.Count} pacientes detectados.";
            string fileName = $"Reporte_Abandonos_{_dateTimeProvider.LocalNow:yyyyMMdd}.xlsx";

            foreach (var secretarie in secretaries)
            {
                await _emailService.SendEmailWithAttachmentAsync(
                to: secretarie.Email,
                subject: subject,
                body: body,
                attachmentBytes: excelBytes,
                attachmentFileName: fileName
                );
            }
        }
        private async Task<Byte[]> GenerateExcel(List<AlertPatientAbsenceDto> patientsAlerts)
        {
            byte[] excelBytes;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Pacientes Abandonos");

                worksheet.Cells[1, 1].Value = "PatientId Paciente";
                worksheet.Cells[1, 2].Value = "Nombre Completo";
                worksheet.Cells[1, 3].Value = "PatientEmail";
                worksheet.Cells[1, 4].Value = "Fecha Ultima Falta";

                using (var range = worksheet.Cells[1, 1, 1, 4])
                    range.Style.Font.Bold = true;

                int actualRow = 2;
                foreach (var item in patientsAlerts)
                {
                    worksheet.Cells[actualRow, 1].Value = item.PatientId;
                    worksheet.Cells[actualRow, 2].Value = item.PatientFullName;
                    worksheet.Cells[actualRow, 3].Value = item.PatientEmail;
                    worksheet.Cells[actualRow, 4].Value = item.LastAbsence.ToString("dd/MM/yyyy");
                    actualRow++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                excelBytes = await package.GetAsByteArrayAsync();
            }

            return excelBytes;
        }
        private async Task SendWhatsApps(List<AlertPatientAbsenceDto> patientsAlerts)
        {
            foreach (var patientAlert in patientsAlerts)
            {
                var message = $"Hola, {patientAlert.PatientFullName} 👋" +
                    "En [Nombre de la Clínica] nos preocupa tu bienestar y queremos acompañarte en tu proceso de rehabilitación y cuidado." +
                    "\nNotamos que no pudiste asistir a tus últimas dos sesiones programadas. Te recordamos que la continuidad es clave para ver resultados." +
                    "\n¿Necesitas reprogramar?" +
                    "\nRecuerda que puedes cancelar o reprogramar tus turnos con anticipación llamando al numero de tu clinica ¡Estamos para ayudarte! 💙";

                await _whatsAppService.SendWhatsAppAsync(message);
            }
        }
        private List<CreateAuditLogCommand> MapToAuditLogs(List<AlertPatientAbsenceDto> patientsAlerts)
        {
            return patientsAlerts.Select(patientAlert => new CreateAuditLogCommand
            {
                UserId = null,
                Action = "PatientAbsenceAlert",
                EntityType = "Patient",
                EntityId = patientAlert.PatientId.ToString(),
                Details = JsonSerializer.Serialize(new
                {
                    patientAlert.PatientId,
                    patientAlert.UserId,
                    patientAlert.PatientFullName,
                    patientAlert.PatientEmail,
                    patientAlert.LastAbsence,
                    DiscountedPoints = 20,
                    Note = "Alerta lanzada por tener las ultimas 2 sesiones sin acudir."
                })
            }).ToList();

        }
    }
}
