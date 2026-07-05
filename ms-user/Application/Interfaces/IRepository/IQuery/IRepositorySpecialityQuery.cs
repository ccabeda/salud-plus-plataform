using Domain.Entities;
using Application.DTOs;

namespace Application.Interfaces.IRepository.IQuery;

public interface IRepositorySpecialityQuery
{
    Task<bool> Exists(int id);
    Task<Speciality?> GetById(int id);
    Task<bool> HasProfessionals(int id);
    Task<PagedResultResponse<SpecialityResponse>> GetSpecialities(string? name, string? description, int? disciplineId, int page, int pageSize);
}
