using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Appointments.Handlers
{
    public class GetMonthlyProfessionalAppointmentsHandler : IGetMonthlyProfessionalAppointmentsHandler
    {
        private readonly IRepositoryAppointmentQuery _appointmentQueryRepository;

        public GetMonthlyProfessionalAppointmentsHandler(IRepositoryAppointmentQuery appointmentQueryRepository)
        {
            _appointmentQueryRepository = appointmentQueryRepository;
        }

        public async Task<List<ProfessionalMonthAppointmentsDto>> HandleAsync(int professionalId, int year, int month, CancellationToken ct)
        {
            if (professionalId <= 0)
                throw new ArgumentException("El profesional es inválido.");

            if (year <= 0)
                throw new ArgumentException("El año es inválido.");

            if (month < 1 || month > 12)
                throw new ArgumentException("El mes es inválido.");

            return await _appointmentQueryRepository
                .GetMonthlyAppointmentsByProfessionalIdAsync(
                    professionalId,
                    year,
                    month,
                    ct);
        }
    }
}
