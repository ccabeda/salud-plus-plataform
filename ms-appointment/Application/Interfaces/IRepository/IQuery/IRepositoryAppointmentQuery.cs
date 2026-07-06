using Application.DTOs;
using Application.UseCases.Appointments.Handlers;
using Application.UseCases.Appointments.Queries;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRepository.IQuery
{
    public interface IRepositoryAppointmentQuery
    {
        public Task<bool> ExistAppointmentById(Guid id, CancellationToken ct = default);
        public Task<bool> AppointmentAsistanceById(Guid id, CancellationToken ct = default);
        public Task<bool> AppointmentIsActiveById(Guid id, DateTime today, CancellationToken ct = default );
        Task<bool> ExistsOverlappingAppointmentAsync(int professionalId, DateTime startAt, DateTime endAt, CancellationToken ct = default);
        Task<bool> ExistsOverlappingAppointmentForPatientAsync(int patientId, DateTime startAt, DateTime endAt, CancellationToken ct = default);
        Task<Appointment?> GetOverlappingAppointmentAsync(int professionalId, DateTime startAt, DateTime endAt, CancellationToken ct = default);
        Task<Appointment?> GetOverlappingAppointmentForPatientAsync(int patientId, DateTime startAt, DateTime endAt, CancellationToken ct = default);
        Task<Appointment?> GetByIdAsync(Guid appointmentId, CancellationToken ct = default);
        Task<bool> HasAnyByPatientIdAsync(int patientId, CancellationToken ct = default);
        Task<bool> HasAnyByProfessionalIdAsync(int professionalId, CancellationToken ct = default);
        Task<List<Appointment>> GetActiveByPatientIdAsync(int patientId, CancellationToken ct = default);
        Task<List<Appointment>> GetActiveByProfessionalIdAsync(int professionalId, CancellationToken ct = default);
        Task<List<Appointment>> GetByPatientIdAndDisciplineAsync(int patientId, SessionEnums.Disciplines discipline, CancellationToken ct = default);
        Task<List<Appointment>> GetTodayByProfessionalIdAsync(int professionalId, CancellationToken ct = default);
        Task<Appointment?> GetNextByPatientIdAsync(int patientId, CancellationToken ct = default);
        public Task<List<Appointment>> GetNextByListPatientsIdsAsync (List<int> patientsIds , CancellationToken ct = default);
        public Task<List<Appointment>> GetAppointmentsForNotificationAsync(int inHowManyDays, CancellationToken ct);
        public Task<List<Appointment>> GetByProfessionalsIdsAndMonthAsync(List<int> professionalsIds, GetActiveAppointmentsByDisciplineQuery query, CancellationToken ct = default);
        public Task<int> GetAppointmentsAmmountByPatientAndProfessionalIdAsync(int patientId, int professionalId, CancellationToken ct = default);
        public Task<bool> ExistAppointmentByPatientAndProfessionalIdsAsync(int patientId, int professionalId, CancellationToken ct);
        Task<int> CountAbsencesByPatientIdExpired(int patientId, CancellationToken ct);
        Task<List<SpecialAppointmentDto>> GetSpecialAppointmentsByProfessionalIdAsync(int professionalId, CancellationToken ct);
        Task<List<ProfessionalMonthAppointmentsDto>> GetMonthlyAppointmentsByProfessionalIdAsync(int professionalId, int year, int month, CancellationToken ct);
        Task<MonthlyAppointmentAssistanceCountDto> GetMonthlyAppointmentAssistanceCountAsync(int year, int month, CancellationToken ct);
        public Task<Dictionary<int, List<(Guid AppointmentId, DateTime StartAt)>>> GetAppointmentsForAbsenceAlertAsync(CancellationToken ct);
    }
}
