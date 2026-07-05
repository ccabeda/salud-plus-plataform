using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.IRepository.IQuery;

public interface IRepositoryPatientQuery
{
    Task<PatientDetailResponse?> GetById(int id);
    Task<Patient?> GetEntityById(int id);
    Task<Patient?> GetEntityByUserId(int userId);
    Task<List<PatientDetailResponse>> GetAllClinicPatients(int clinicId);
    Task<List<PatientDetailResponse>> GetByIds(List<int> ids);
    Task<List<Patient>> GetEntitiesByUserIds(List<int> userIds);
}
