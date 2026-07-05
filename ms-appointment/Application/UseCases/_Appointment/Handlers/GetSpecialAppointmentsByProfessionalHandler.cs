using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases._Appointment.Handlers
{
    public class GetSpecialAppointmentsByProfessionalHandler : IGetSpecialAppointmentsByProfessionalHandler
    {
        private readonly IRepositoryAppointmentQuery _appointmentQueryRepository;

        public GetSpecialAppointmentsByProfessionalHandler(IRepositoryAppointmentQuery appointmentQueryRepository)
        {
            _appointmentQueryRepository = appointmentQueryRepository;
        }
        public async Task<List<SpecialAppointmentDto>> HandleAsync(int professionalId, CancellationToken ct)
        {
            if (professionalId <= 0)
                throw new ArgumentException("El profesional es inválido.");

            return await _appointmentQueryRepository
                .GetSpecialAppointmentsByProfessionalIdAsync(professionalId, ct);
        }
    }
}
