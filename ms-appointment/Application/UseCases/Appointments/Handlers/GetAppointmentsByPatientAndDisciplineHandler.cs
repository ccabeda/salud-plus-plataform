using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Domain.Enums;

namespace Application.UseCases.Appointments.Handlers
{
    public class GetAppointmentsByPatientAndDisciplineHandler : IGetAppointmentsByPatientAndDisciplineHandler
    {
        private readonly IRepositoryAppointmentQuery _repository;

        public GetAppointmentsByPatientAndDisciplineHandler(IRepositoryAppointmentQuery repository)
        {
            _repository = repository;
        }
        public async Task<List<AppointmentDto>> GetAppointmentsAsync(int patientId, SessionEnums.Disciplines discipline, CancellationToken ct)
        {
            if (patientId <= 0)
                throw new ArgumentException("El id del paciente es inválido.");

            var response = await _repository.GetByPatientIdAndDisciplineAsync(patientId, discipline, ct);

            return response.Select(r => new AppointmentDto {
                Id = r.Id,
                PatientId = r.PatientId,
                ProfessionalId = r.ProfessionalId,
                SessionId = r.Session?.Id,
                StartAt = r.StartAt,
                EndAt = r.EndAt,
                Asistence = r.Asistence,
                PatientLevel = r.PatientLevel,
                Free = r.Free,
            }).ToList();
        }
    }
}
