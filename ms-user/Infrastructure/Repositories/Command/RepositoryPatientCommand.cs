using Application.Interfaces.IRepository.ICommand;
using Domain.Entities;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories.Command;

public class RepositoryPatientCommand : IRepositoryPatientCommand
{
    private readonly ApplicationDbContext _context;

    public RepositoryPatientCommand(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddPatientAsync(Patient patient)
    {
        await _context.Patients.AddAsync(patient);
    }

    public void UpdatePatient(Patient patient) => _context.Patients.Update(patient);

    public void UpdatePatients(IEnumerable<Patient> patients) => _context.Patients.UpdateRange(patients);

    public async Task SavePatientAsync()
    {
        await _context.SaveChangesAsync();
    }
}
