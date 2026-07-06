using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IMedicalHistoryRepository
    {
        Task AddAsync(MedicalHistory history);
        Task<MedicalHistory?> GetByIdAsync(int id);
        Task<IEnumerable<MedicalHistory>> GetByPatientIdAsync(int patientId);
        Task<(IEnumerable<MedicalHistory> Items, int TotalCount)> GetPagedByPatientIdAsync(int patientId, int pageNumber, int pageSize);
        Task<MedicalHistory?> GetPendingExerciseByPatientIdAsync(int patientId);
        Task<MedicalHistory?> GetPendingExerciseByPatientAndProfessionalAsync(int patientId, int professionalId);
        Task<IEnumerable<MedicalHistory>> GetAllAsync();
        Task<(IEnumerable<MedicalHistory> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);

        Task<int> GetAbandonmentCountByMonthAsync(int year, int month);

        Task<(IEnumerable<MedicalHistory> Items, int TotalCount)> GetCompletedExercisesByPatientIdAsync(int patientId, int? professionalId, int pageNumber, int pageSize);

        Task UpdateAsync(MedicalHistory history);
        Task DeleteAsync(MedicalHistory history);
    }
}
