using Domain.Entities;

namespace Application.Interfaces.IRepository.ICommand;

public interface IRepositoryPatientCommand
{
    Task AddPatientAsync(Patient patient);
    Task UpdatePatientAsync(Patient patient);
    Task UpdatePatientsAsync(IEnumerable<Patient> patients);
    Task SavePatientAsync();
}