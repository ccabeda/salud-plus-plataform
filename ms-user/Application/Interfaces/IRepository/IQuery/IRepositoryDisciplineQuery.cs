using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.IRepository.IQuery;

public interface IRepositoryDisciplineQuery
{
    Task<Discipline?> GetById(int id);
    Task<bool> HasSpecialities(int id);
    Task<PagedResultResponse<DisciplineResponse>> GetDisciplines(string? name, string? description, int page, int pageSize);
}
