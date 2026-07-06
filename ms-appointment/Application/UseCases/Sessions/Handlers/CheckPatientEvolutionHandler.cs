using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Application.UseCases.AuditLogs.Commands;
using Application.UseCases.Sessions.Commands;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.UseCases.Sessions.Handlers
{
    public class CheckPatientEvolutionHandler : ICheckPatientEvolutionHandler
    {
        private readonly IRepositoryAppointmentQuery _repositoryAppointmentQuery;
        private readonly IRepositorySessionQuery _repositorySessionQuery;
        private readonly IMicroserviceUser _microserviceUser;
        private readonly IEmailService _emailService;
        private readonly IMicroserviceHistory _microserviceHistory;
        private readonly ILogger<CheckPatientEvolutionHandler> _logger;

        public CheckPatientEvolutionHandler(
            IRepositoryAppointmentQuery repositoryAppointmentQuery,
            IMicroserviceUser microserviceUser,
            IEmailService emailService,
            IRepositorySessionQuery repositorySessionQuery,
            IMicroserviceHistory microserviceHistory,
            ILogger<CheckPatientEvolutionHandler> logger)
        {
            _repositoryAppointmentQuery = repositoryAppointmentQuery;
            _microserviceUser = microserviceUser;
            _emailService = emailService;
            _repositorySessionQuery = repositorySessionQuery;
            _microserviceHistory = microserviceHistory;
            _logger = logger;
        }

        public async Task HandleAsync(CheckPatientEvolutionCommand command, CancellationToken cancellationToken)
        {

            var appointment = await _repositoryAppointmentQuery.GetByIdAsync(command.AppointmentId);
            if (appointment == null) return;

            var countWorsensSessions = await _repositorySessionQuery.GetWorseCountInLastThreeSessionsAsync(appointment.PatientId);

            if (countWorsensSessions > 2)
            {
                var token = await _microserviceUser.GetTokenAsync();

                var requestData = new ProfessionalIdsByDisciplineResponse
                {
                    Professionals = new List<ProfessionalByDisciplineResponse>
                    {
                        new ProfessionalByDisciplineResponse { ProfessionalId = appointment.ProfessionalId }
                    }
                };

                var professionals = await _microserviceUser.GetProfessionalNamesFromProfessionalIdsAsync(requestData, token);
                var professional = professionals.FirstOrDefault()
                    ?? throw new InvalidOperationException("No se pudo obtener la informacion del profesional.");

                var patients = await _microserviceUser.GetPatientDataFromPatientsIdsAsync(new List<int>() { appointment.PatientId }, token);

                var patient = patients.FirstOrDefault()
                    ?? throw new InvalidOperationException("No se pudo obtener la informacion del paciente.");
                try
                {
                    await _emailService.SendEmailAsync(
                        professional.Email,
                         "[ALERTA DE EVOLUCIÓN CLÍNICA] - Seguimiento de Paciente",
                            $"Estimado/a Profesional,\n\n" +
                            $"Le informamos que el sistema de monitoreo automático de Salud+ ha detectado una tendencia desfavorable en uno de sus pacientes asignados.\n\n" +
                            $"Detalle del Paciente:\n" +
                            $"  Nombre y Apellido: {patient.FullName}\n" +
                            $"  Alerta: Registra una evolución calificada como 'Empeoramiento' de forma consecutiva en las últimas tres (3) sesiones.\n\n" +
                            $"Se sugiere revisar la historia clínica del paciente, evaluar las métricas registradas y considerar un ajuste en el plan de tratamiento actual.\n\n" +
                            $"Atentamente,\n" +
                            $"Soporte de Monitoreo Automatizado\n" +
                        $"Salud+");

                    var auditlogCommand = new CreateAuditLogCommand
                    {
                        UserId = null,
                        Action = "PatientWorseningAlert",
                        EntityType = "Patient",
                        EntityId = appointment.PatientId.ToString(),
                        Details = JsonSerializer.Serialize(new
                        {
                            professionalName = professional.FullName,
                            appointment.ProfessionalId,
                            professional.SpecialityName,
                            professional.DisciplineName,
                            patientName = patient.FullName,
                            appointment.PatientId,
                            Note = "Alerta lanzada por tener las ultimas 3 sesiones empeorando."
                        })
                    };

                    await _microserviceHistory.CreateOneAuditLogAsync(auditlogCommand, token);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "No se pudo notificar o auditar la alerta de empeoramiento para el paciente {PatientId} y profesional {ProfessionalId}.",
                        appointment.PatientId,
                        appointment.ProfessionalId);
                }
            }

        }
    }
}
