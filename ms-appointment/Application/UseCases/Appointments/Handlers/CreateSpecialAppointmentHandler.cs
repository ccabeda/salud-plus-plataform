using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Application.UseCases.Appointments.Commands;
using Application.UseCases.AuditLogs.Commands;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.UseCases.Appointments.Handlers
{
    public class CreateSpecialAppointmentHandler : ICreateSpecialAppointmentHandler
    {
        private readonly IRepositoryAgendaQuery _agendaQuery;
        private readonly IRepositoryAppointmentQuery _appointmentQuery;
        private readonly IRepositoryAppointmentCommand _appointmentCommand;
        private readonly IMicroserviceHistory _microserviceHistory;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateSpecialAppointmentHandler(
            IRepositoryAgendaQuery agendaQuery,
            IRepositoryAppointmentQuery appointmentQuery,
            IRepositoryAppointmentCommand appointmentCommand,
            IMicroserviceHistory microserviceHistory,
            IDateTimeProvider dateTimeProvider)
        {
            _agendaQuery = agendaQuery;
            _appointmentQuery = appointmentQuery;
            _appointmentCommand = appointmentCommand;
            _microserviceHistory = microserviceHistory;
            _dateTimeProvider = dateTimeProvider;
        }
        public async Task<Guid> HandleAsync(CreateSpecialAppointmentCommand command,int userId, CancellationToken ct)
        {
            if (command.ProfessionalId <= 0)
            {
                throw new ArgumentException("El profesional es inválido.");
            }

            if (command.StartAt >= command.EndAt)
            {
                throw new ArgumentException("La fecha de inicio debe ser menor a la de fin.");
            }

            if (command.StartAt <= _dateTimeProvider.UtcNow)
            {
                throw new ArgumentException("La fecha de inicio del bloqueo debe ser a futuro.");
            }

            if (command.EndAt <= _dateTimeProvider.UtcNow)
            {
                throw new ArgumentException("La fecha de fin del bloqueo debe ser a futuro.");
            }

            if (string.IsNullOrWhiteSpace(command.Reason))
            {
                throw new ArgumentException("Debe indicar un motivo.");
            }

            var worksAt = await _agendaQuery.ProfessionalWorksAtAsync(
                    command.ProfessionalId,
                    command.StartAt,
                    command.EndAt,
                    ct);

            if (!worksAt)
            {
                throw new ArgumentException("El profesional no trabaja en ese horario.");
            }
            var overlappingAppointment = await _appointmentQuery
                    .GetOverlappingAppointmentAsync(
                        command.ProfessionalId,
                        command.StartAt,
                        command.EndAt,
                        ct);

            if (overlappingAppointment is not null)
            {
                var message = overlappingAppointment.IsSpecialAppointment
                    ? "Ya existe un bloqueo cargado en ese horario."
                    : "No se puede bloquear este horario porque ya existe un turno reservado.";

                throw new ArgumentException(message);
            }

            var appointment = new Appointment
            {
                PatientId = 0,
                ProfessionalId = command.ProfessionalId,
                StartAt = command.StartAt,
                EndAt = command.EndAt,
                Asistence = false,
                Free = false,
                IsSpecialAppointment = true,
                Reason = command.Reason
            };

            var appointmentId = await _appointmentCommand
                .Add(appointment, ct);

            //auditar
            await _microserviceHistory.CreateOneAuditLogAsync(new CreateAuditLogCommand {
                UserId = userId,
                Action = "ProfessionalScheduleBlocked",
                EntityType = "Professional",
                EntityId = command.ProfessionalId.ToString(),
                Details = JsonSerializer.Serialize(new
                {
                    command.ProfessionalId,
                    command.StartAt,
                    command.EndAt,
                    command.Reason,
                    Note = "Profesional no estara disponible."
                })
            });

            return appointmentId; 
        }
    }
}
