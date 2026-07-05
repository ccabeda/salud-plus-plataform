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
    public class GetNextAppointmentByPatientHandler : IGetNextAppointmentByPatientHandler
    {
        private readonly IRepositoryAppointmentQuery _repository;

        public GetNextAppointmentByPatientHandler(
            IRepositoryAppointmentQuery repository)
        {
            _repository = repository;
        }
        public async Task<Appointment?> GetNextByPatientIdAsync(int patientId, CancellationToken ct)
        {
            if (patientId <= 0)
                throw new ArgumentException("El id del paciente es inválido.");

            var appointment = await _repository.GetNextByPatientIdAsync(patientId, ct);

            if (appointment == null)
                throw new KeyNotFoundException("El paciente no tiene proximos turnos.");

            return appointment;
        }
    }
}
