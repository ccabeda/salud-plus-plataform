using Domain.Entities;

namespace Application.Interfaces.IRepository.ICommand;

public interface IRepositorySpecialityCommand
{
    Task Create(Speciality speciality);
    void Update(Speciality speciality);
    void Delete(Speciality speciality);
    Task Save();
}
