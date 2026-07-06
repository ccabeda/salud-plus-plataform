using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Domain.Entities;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Appointments.Handlers
{
    public class GetNextAppointmentsByListPatientsIdsHandler : IGetNextAppointmentsByListPatientsIdsHandler
    {
        private readonly IRepositoryAppointmentQuery _repositoryAppointment;

        public GetNextAppointmentsByListPatientsIdsHandler(IRepositoryAppointmentQuery repositoryAppointment)
        {
            _repositoryAppointment = repositoryAppointment;
        }
        public async Task<List<NextAppointmentDto>> HandleAsync(List<int> patientsIds, CancellationToken ct = default)
        {
            if (patientsIds == null || patientsIds.Count() == 0)
                throw new BadRequestException("Lista de ids de pacientes esta vacia");

            var validsIds = patientsIds.Where(id => id > 0).ToList();

            if (validsIds.Count() == 0)
                throw new BadRequestException("No hay ninguna id de la lista que sea valida ( id > 0 )");

            var appointments = await _repositoryAppointment.GetNextByListPatientsIdsAsync(validsIds, ct);

            return  this.MapToAPpointmentDetailedDtos(appointments);
        }

        private List<NextAppointmentDto> MapToAPpointmentDetailedDtos(List<Appointment> appointments)
        {
            return appointments.Select(a => new NextAppointmentDto
            {
                Id = a.Id,
                PatientId = a.PatientId,
                ProfessionalId = a.ProfessionalId,
                StartAt = a.StartAt,
                EndAt = a.EndAt,
            }).ToList();
        }
    }
}
