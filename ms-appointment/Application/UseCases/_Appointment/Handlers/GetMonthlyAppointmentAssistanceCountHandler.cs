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
    public class GetMonthlyAppointmentAssistanceCountHandler : IGetMonthlyAppointmentAssistanceCountHandler
    {
        private readonly IRepositoryAppointmentQuery _appointmentRepository;

        public GetMonthlyAppointmentAssistanceCountHandler(IRepositoryAppointmentQuery appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }
        public Task<MonthlyAppointmentAssistanceCountDto> HandleAsync(int year, int month, CancellationToken ct)
        {
            if (year <= 0)
            {
                throw new ArgumentException("El año ingresado no es valido");
            }
            if (month <=0 || month >=13)
            {
                throw new ArgumentException("El mes ingresado no es valido");
            }

            return _appointmentRepository.GetMonthlyAppointmentAssistanceCountAsync(year, month, ct);
        }
    }
}
