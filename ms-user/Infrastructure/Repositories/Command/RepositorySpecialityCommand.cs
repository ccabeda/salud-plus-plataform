using Application.Interfaces.IRepository.ICommand;
using Domain.Entities;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories.Command;

public class RepositorySpecialityCommand : IRepositorySpecialityCommand
{
    private readonly ApplicationDbContext _context;

    public RepositorySpecialityCommand(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Create(Speciality speciality) => await _context.Specialities.AddAsync(speciality);

    public void Update(Speciality speciality) => _context.Specialities.Update(speciality);

    public void Delete(Speciality speciality) => _context.Specialities.Remove(speciality);

    public async Task Save() => await _context.SaveChangesAsync();
}
