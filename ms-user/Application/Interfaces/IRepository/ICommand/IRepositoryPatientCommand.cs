using Domain.Entities;

namespace Application.Interfaces.IRepository.ICommand;

public interface IRepositoryPatientCommand
{
    Task AddPatientAsync(Patient patient);
    void UpdatePatient(Patient patient);
    void UpdatePatients(IEnumerable<Patient> patients);
    Task SavePatientAsync();
}
