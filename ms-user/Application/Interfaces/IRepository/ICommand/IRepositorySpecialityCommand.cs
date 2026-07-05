using Domain.Entities;

namespace Application.Interfaces.IRepository.ICommand;

public interface IRepositorySpecialityCommand
{
    Task Create(Speciality speciality);
    Task Update(Speciality speciality);
    void Delete(Speciality speciality);
    Task Save();
}
