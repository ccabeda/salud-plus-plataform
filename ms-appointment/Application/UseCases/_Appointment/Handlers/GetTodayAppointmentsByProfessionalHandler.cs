using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases._Appointment.Handlers
{
    public class GetTodayAppointmentsByProfessionalHandler : IGetTodayAppointmentsByProfessionalHandler
    {
        private readonly IRepositoryAppointmentQuery _repository;
        private readonly IMicroserviceUser _microserviceUser;

        public GetTodayAppointmentsByProfessionalHandler(
            IRepositoryAppointmentQuery repository, IMicroserviceUser microserviceUser)
        {
            _repository = repository;
            _microserviceUser = microserviceUser;
        }
        public async Task<List<AppointmentTodayDto>> GetTodayByProfessionalIdAsync(int professionalId, CancellationToken ct)
        {
            if (professionalId <= 0)
                throw new ArgumentException("El id del profesional es inválido.");

            var appointments = await _repository.GetTodayByProfessionalIdAsync(professionalId, ct);
            if (!appointments.Any())
                return new List<AppointmentTodayDto>();

            var patientsIds = appointments.Select(a => a.PatientId).Distinct().ToList();

            //PatientData
            var patientsData = await _microserviceUser.GetPatientNamesFromPatientsIdsAsync(patientsIds);
            var dictionaryPatients = patientsData
                .GroupBy(p => p.PatientId)
                .ToDictionary(group => group.Key, group => group.First());

            var response = appointments.Select(a => new AppointmentTodayDto
            {
                AppointmentId = a.Id,
                StartAt = a.StartAt,
                EndAt = a.EndAt,
                PatientId = a.PatientId,
                Patient = dictionaryPatients.TryGetValue(a.PatientId, out var patient)
                                ? patient.FullName
                                : "Paciente No Encontrado",
                Asistence = a.Asistence,
                Session = a.Session
            }).ToList();

            return response;
        }
    }
}
