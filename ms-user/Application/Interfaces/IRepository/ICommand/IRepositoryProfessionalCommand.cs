using Domain.Entities;

namespace Application.Interfaces.IRepository.ICommand;

public interface IRepositoryProfessionalCommand
{
    Task Create(Professional professional);
    Task<Professional?> GetByUserId(int userId);
    Task Save();
}
