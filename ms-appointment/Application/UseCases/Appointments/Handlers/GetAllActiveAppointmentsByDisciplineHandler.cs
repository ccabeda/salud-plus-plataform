using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Application.UseCases.Appointments.Queries;
using Domain.Enums;
using System.Globalization;

namespace Application.UseCases.Appointments.Handlers
{
    public class GetAllActiveAppointmentsByDisciplineHandler : IGetAllActiveAppointmentsByDisciplineHandler
    {
        private readonly IMicroserviceUser _MicroserviceUser;
        private readonly IRepositoryAppointmentQuery _repositoryAppointment;
        public GetAllActiveAppointmentsByDisciplineHandler(IMicroserviceUser microserviceUser, IRepositoryAppointmentQuery repositoryAppointment)
        {
            _MicroserviceUser = microserviceUser;
            _repositoryAppointment = repositoryAppointment;
        }

        public async Task<List<List<AppointmentsOfWeek>>> HandleAsync(DisciplinesEnums discipline, GetActiveAppointmentsByDisciplineQuery query, CancellationToken ct = default)
        {

            int disciplineId = (int)discipline;

            var professionals = await _MicroserviceUser.GetProfessionalIdsByDisciplineAsync(disciplineId);

            if (query.ProfessionalId.HasValue)
            {
                professionals = professionals.Where(p => p.ProfessionalId == query.ProfessionalId.Value).ToList();
            }
            var professionalsIds = professionals.Select(p => p.ProfessionalId).ToList();

            var startMonth = new DateTime(query.Year, query.Month, 1);
            var endMonth = startMonth.AddMonths(1);

            var appointments = await _repositoryAppointment.GetByProfessionalsIdsAndMonthAsync(professionalsIds, query, ct);

            if (!appointments.Any())
                return new List<List<AppointmentsOfWeek>>(); 

            var dictionaryProfessionals = professionals.ToDictionary(p => p.ProfessionalId);

            var uniquePatientIds = appointments.Select(a => a.PatientId).Distinct().ToList();
            
            var patientsData = await _MicroserviceUser.GetPatientNamesFromPatientsIdsAsync(uniquePatientIds);
            var dictionaryPatients = patientsData.ToDictionary(p => p.PatientId);
            
            var calendarStructure = appointments
                .GroupBy(a => CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                    a.StartAt,
                    CalendarWeekRule.FirstDay,
                    DayOfWeek.Sunday))
                .OrderBy(weekGroup => weekGroup.Key) 
                .Select(weekGroup => weekGroup
                    .GroupBy(a => a.StartAt.DayOfWeek) 
                    .OrderBy(dayGroup => dayGroup.Key) 
                    .Select(dayGroup => new AppointmentsOfWeek
                    {
                        DayName = dayGroup.Key.ToString(), 
                        DayNumber = (int)dayGroup.Key,       
                        Appointments = dayGroup.Select(a => new AppointmentDetailedDto
                        {
                            AppointmentId = a.Id,
                            StartAt = a.StartAt,
                            EndAt = a.EndAt,
                            Asistence = a.Asistence,
                            Patient = dictionaryPatients.TryGetValue(a.PatientId, out var patient)
                                ? patient.FullName
                                : "Paciente No Encontrado",
                            Professional = dictionaryProfessionals.TryGetValue(a.ProfessionalId, out var prof)
                                ? prof.FullName 
                                : "Profesional Desconocido",
                            IsSpecialAppointment = a.IsSpecialAppointment,
                        }).ToList()
                    }).ToList()
                ).ToList();

            return calendarStructure;
        }
    }
}
