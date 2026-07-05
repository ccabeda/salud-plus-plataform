using Domain.Entities;

namespace Application.Interfaces.IRepository.ICommand;

public interface IRepositoryDisciplineCommand
{
    Task Create(Discipline discipline);
    void Update(Discipline discipline);
    void Delete(Discipline discipline);
    Task Save();
}
