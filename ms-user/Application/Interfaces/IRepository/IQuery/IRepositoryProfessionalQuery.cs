using Application.DTOs;

namespace Application.Interfaces.IRepository.IQuery;

public interface IRepositoryProfessionalQuery
{
    Task<ProfessionalDetailResponse?> GetById(int id);
    Task<List<ProfessionalByDisciplineResponse>> GetByDiscipline(int disciplineId, int? clinicId);
    Task<List<ProfessionalDetailResponse>> GetByIds(List<int> ids);
}
