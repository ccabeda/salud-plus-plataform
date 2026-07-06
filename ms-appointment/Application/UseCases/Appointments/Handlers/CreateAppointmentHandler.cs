using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Application.UseCases.Appointments.Commands;
using Domain.Entities;
using Domain.Enums;


namespace Application.UseCases.Appointments.Handlers
{
    public class CreateAppointmentHandler : ICreateAppointmentHandler
    {
        private readonly IRepositoryAppointmentCommand _appointmentCommandRepository;
        private readonly IRepositoryAgendaQuery _agendaQueryRepository;
        private readonly IRepositoryAppointmentQuery _appointmentQueryRepository;
        private readonly IMicroserviceUser _microserviceUser;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateAppointmentHandler(
            IRepositoryAppointmentCommand appointmentCommandRepository, 
            IRepositoryAgendaQuery agendaQueryRepository, 
            IRepositoryAppointmentQuery appointmentQueryRepository, 
            IMicroserviceUser microserviceUser,
            IDateTimeProvider dateTimeProvider)
        {
            _appointmentCommandRepository = appointmentCommandRepository;
            _agendaQueryRepository = agendaQueryRepository;
            _appointmentQueryRepository = appointmentQueryRepository;
            _microserviceUser = microserviceUser;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<Guid> CreateAppointmentAsync(CreateAppointmentCommand command, CancellationToken ct)
        {
            if (command.StartAt <= _dateTimeProvider.UtcNow)
                throw new ArgumentException("La fecha de inicio del turno debe ser a futuro.");

            if (command.EndAt <= _dateTimeProvider.UtcNow)
                throw new ArgumentException("La fecha de finalizacion del turno debe ser a futuro.");

            if (command.StartAt >= command.EndAt)
                throw new ArgumentException("La hora de inicio debe ser menor a la hora de fin.");

            var professionalWorks = await _agendaQueryRepository.ProfessionalWorksAtAsync(
                    command.ProfessionalId,
                    command.StartAt,
                    command.EndAt,
                    ct);

            if (!professionalWorks)
                throw new ArgumentException("El profesional no trabaja en ese dia u horario.");

            var conflictingProfessionalAppointment = await _appointmentQueryRepository.GetOverlappingAppointmentAsync(command.ProfessionalId, command.StartAt, command.EndAt, ct);

            if (conflictingProfessionalAppointment is not null)
                throw new ArgumentException($"El profesional ya tiene reservado un turno de {FormatLocalTime(conflictingProfessionalAppointment.StartAt)} a {FormatLocalTime(conflictingProfessionalAppointment.EndAt)}.");

            var conflictingPatientAppointment = await _appointmentQueryRepository.GetOverlappingAppointmentForPatientAsync(command.PatientId, command.StartAt, command.EndAt, ct);

            if (conflictingPatientAppointment is not null)
                throw new ArgumentException($"El paciente ya tiene reservado un turno de {FormatLocalTime(conflictingPatientAppointment.StartAt)} a {FormatLocalTime(conflictingPatientAppointment.EndAt)}.");

            var patientLevelData = await this.LevelAndFreeDependingOnPatientLevelAsync(command.PatientId, command.ProfessionalId);

            var appointment = new Appointment
            {
                PatientId = command.PatientId,
                ProfessionalId = command.ProfessionalId,
                StartAt = command.StartAt,
                EndAt = command.EndAt,
                PatientLevel = patientLevelData.level,
                Free = patientLevelData.isFree,
            };

            var appointmentId = await _appointmentCommandRepository.Add(appointment);

            return appointmentId;
        }

        private static string FormatLocalTime(DateTime value)
        {
            var utcValue = value.Kind == DateTimeKind.Utc
                ? value
                : DateTime.SpecifyKind(value, DateTimeKind.Utc);

            return utcValue.ToLocalTime().ToString("HH:mm");
        }

        private async Task<(string level, bool isFree)> LevelAndFreeDependingOnPatientLevelAsync(int patientId, int professionalId)
        {
            var patientData = await _microserviceUser.GetPatientDataFromPatientsIdsAsync(new List<int> { patientId });

            var patient = patientData.FirstOrDefault()
                ?? throw new InvalidOperationException("No se pudo obtener la informacion del paciente.");

            var level = patient.Level;
            
            if (level == PatientLevelsEnums.Bronze.ToString() || level == PatientLevelsEnums.Silver.ToString())
                return (level, false);

            var appointmentsAmmount = await _appointmentQueryRepository.GetAppointmentsAmmountByPatientAndProfessionalIdAsync(patientId, professionalId);

            if (level == PatientLevelsEnums.Gold.ToString())
            {
                if (appointmentsAmmount % 10 == 9)
                    return (level, true);
            }

            if (level == PatientLevelsEnums.Platinum.ToString())
            {
                if (appointmentsAmmount % 5 == 4)
                    return (level, true);
            }

            return(level, false);
        }
    }
}
