using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases._Appointment.Handlers
{
    public class GetActiveAppointmentsByPatientHandler : IGetActiveAppointmentsByPatientHandler
    {
        private readonly IRepositoryAppointmentQuery _repository;

        public GetActiveAppointmentsByPatientHandler(IRepositoryAppointmentQuery repository)
        {
            _repository = repository;
        }
        public async Task<List<Appointment>> GetActiveByPatientIdAsync(int patientId, CancellationToken ct)
        {
            if (patientId <= 0)
                throw new ArgumentException("El id del paciente es inválido.");

            var appointments = await _repository.GetActiveByPatientIdAsync(patientId, ct);

            return appointments;
        }

        public async Task<bool> HasAnyByPatientIdAsync(int patientId, CancellationToken ct)
        {
            if (patientId <= 0)
                throw new ArgumentException("El id del paciente es inválido.");

            return await _repository.HasAnyByPatientIdAsync(patientId, ct);
        }
    }
}
